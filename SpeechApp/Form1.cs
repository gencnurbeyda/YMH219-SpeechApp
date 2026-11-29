using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        private SpeechRecognitionEngine recognizer;
        private bool isListening;

        // Komut -> açıklama
        private readonly Dictionary<string, string> commands = new Dictionary<string, string>
        {
            { "hello", "Selamlama yapar" },
            { "what time is it", "Saati söyler" },
            { "what is the date", "Tarihi söyler" },
            { "read text", "Metin kutusundaki yazıyı okur" },
            { "clear text", "Metin kutusunu temizler" },
            { "open notepad", "Not Defteri'ni açar" },
            { "open calculator", "Hesap Makinesi'ni açar" },
            { "change color", "Arka plan rengini değiştirir" },
            { "stop listening", "Dinlemeyi durdurur" },
            { "close application", "Uygulamayı kapatır" }
        };

        public Form1()
        {
            InitializeComponent();
            LoadVoices();
            LoadCommandList();

            synthesizer.SpeakStarted += (s, e) => SetStatus("Konuşuluyor...");
            synthesizer.SpeakCompleted += (s, e) => SetStatus(isListening ? "Dinleniyor..." : "Hazır");
        }

        // ---------------- METİN OKUMA (TTS) ----------------

        private void LoadVoices()
        {
            foreach (InstalledVoice voice in synthesizer.GetInstalledVoices())
            {
                if (voice.Enabled)
                {
                    cmbVoices.Items.Add(voice.VoiceInfo.Name);
                }
            }

            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
        }

        private void BtnSpeak_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtText.Text))
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Speak(txtText.Text);
        }

        private void Speak(string text)
        {
            synthesizer.SpeakAsyncCancelAll();

            if (cmbVoices.SelectedItem != null)
            {
                synthesizer.SelectVoice(cmbVoices.SelectedItem.ToString());
            }
            synthesizer.Rate = trkRate.Value;
            synthesizer.Volume = trkVolume.Value;
            synthesizer.SpeakAsync(text);
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (synthesizer.State == SynthesizerState.Speaking)
            {
                synthesizer.Pause();
                btnPause.Text = "Devam Et";
            }
            else if (synthesizer.State == SynthesizerState.Paused)
            {
                synthesizer.Resume();
                btnPause.Text = "Duraklat";
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            if (synthesizer.State == SynthesizerState.Paused)
            {
                synthesizer.Resume();
            }
            synthesizer.SpeakAsyncCancelAll();
            btnPause.Text = "Duraklat";
        }

        private void BtnSaveWav_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtText.Text)) return;

            using var dialog = new SaveFileDialog { Filter = "WAV Dosyası (*.wav)|*.wav", FileName = "ses.wav" };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            using (var fileSynth = new SpeechSynthesizer())
            {
                if (cmbVoices.SelectedItem != null) fileSynth.SelectVoice(cmbVoices.SelectedItem.ToString());
                fileSynth.Rate = trkRate.Value;
                fileSynth.Volume = trkVolume.Value;
                fileSynth.SetOutputToWaveFile(dialog.FileName);
                fileSynth.Speak(txtText.Text);
            }
            MessageBox.Show("Ses dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TrkRate_Scroll(object sender, EventArgs e) => lblRate.Text = "Hız: " + trkRate.Value;

        private void TrkVolume_Scroll(object sender, EventArgs e) => lblVolume.Text = "Ses: " + trkVolume.Value;

        // ---------------- SESLİ KOMUT (STT) ----------------

        private void LoadCommandList()
        {
            foreach (var cmd in commands)
            {
                lvCommands.Items.Add(new ListViewItem(new[] { cmd.Key, cmd.Value }));
            }
        }

        private bool InitRecognizer()
        {
            if (recognizer != null) return true;

            try
            {
                RecognizerInfo info = SpeechRecognitionEngine.InstalledRecognizers()
                    .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en")
                    ?? SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault();

                if (info == null)
                {
                    MessageBox.Show("Sistemde yüklü bir konuşma tanıma motoru bulunamadı.\n" +
                                    "Windows Ayarlar > Saat ve Dil > Konuşma bölümünden İngilizce konuşma paketini yükleyin.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                recognizer = new SpeechRecognitionEngine(info);

                var choices = new Choices(commands.Keys.ToArray());
                var builder = new GrammarBuilder(choices) { Culture = info.Culture };
                recognizer.LoadGrammar(new Grammar(builder) { Name = "Komutlar" });

                if (chkDictation.Checked)
                {
                    recognizer.LoadGrammar(new DictationGrammar { Name = "Dikte" });
                }

                recognizer.SetInputToDefaultAudioDevice();
                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.SpeechRecognitionRejected += (s, e) => AddLog("? Anlaşılamadı");
                recognizer.AudioLevelUpdated += (s, e) => BeginInvoke(new Action(() => pbAudio.Value = Math.Min(100, e.AudioLevel)));

                AddLog("Tanıma motoru: " + info.Name + " (" + info.Culture.Name + ")");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konuşma tanıma başlatılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                recognizer = null;
                return false;
            }
        }

        private void BtnListen_Click(object sender, EventArgs e)
        {
            if (!isListening)
            {
                if (!InitRecognizer()) return;
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                isListening = true;
                btnListen.Text = "Dinlemeyi Durdur";
                btnListen.BackColor = Color.IndianRed;
                chkDictation.Enabled = false;
                SetStatus("Dinleniyor...");
                AddLog("Dinleme başladı.");
            }
            else
            {
                StopListening();
            }
        }

        private void StopListening()
        {
            if (!isListening) return;
            recognizer.RecognizeAsyncCancel();
            isListening = false;
            btnListen.Text = "Dinlemeyi Başlat";
            btnListen.BackColor = Color.LightGreen;
            chkDictation.Enabled = true;
            pbAudio.Value = 0;
            SetStatus("Hazır");
            AddLog("Dinleme durduruldu.");
        }

        private void ChkDictation_CheckedChanged(object sender, EventArgs e)
        {
            // Dikte ayarı değişince motor yeniden oluşturulsun
            recognizer?.Dispose();
            recognizer = null;
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result.Confidence < 0.5f) return;

            string text = e.Result.Text.ToLower(CultureInfo.InvariantCulture);
            BeginInvoke(new Action(() =>
            {
                AddLog($"> {text}  (güven: %{e.Result.Confidence * 100:0})");

                if (e.Result.Grammar.Name == "Dikte")
                {
                    txtText.AppendText(text + " ");
                    return;
                }

                ExecuteCommand(text);
            }));
        }

        private void ExecuteCommand(string command)
        {
            switch (command)
            {
                case "hello":
                    Speak("Hello! How can I help you?");
                    break;
                case "what time is it":
                    Speak("The time is " + DateTime.Now.ToString("HH:mm"));
                    break;
                case "what is the date":
                    Speak("Today is " + DateTime.Now.ToString("MMMM d, yyyy", CultureInfo.GetCultureInfo("en-US")));
                    break;
                case "read text":
                    if (!string.IsNullOrWhiteSpace(txtText.Text)) Speak(txtText.Text);
                    else Speak("The text box is empty.");
                    break;
                case "clear text":
                    txtText.Clear();
                    Speak("Text cleared.");
                    break;
                case "open notepad":
                    StartProcess("notepad.exe");
                    break;
                case "open calculator":
                    StartProcess("calc.exe");
                    break;
                case "change color":
                    var rnd = new Random();
                    BackColor = Color.FromArgb(rnd.Next(180, 256), rnd.Next(180, 256), rnd.Next(180, 256));
                    break;
                case "stop listening":
                    StopListening();
                    Speak("Listening stopped.");
                    break;
                case "close application":
                    Close();
                    break;
            }
        }

        private void StartProcess(string fileName)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(fileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                AddLog("Açılamadı: " + ex.Message);
            }
        }

        // ---------------- YARDIMCI ----------------

        private void AddLog(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => AddLog(text))); return; }
            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void SetStatus(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => SetStatus(text))); return; }
            lblStatus.Text = "Durum: " + text;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isListening) recognizer.RecognizeAsyncCancel();
            recognizer?.Dispose();
            synthesizer.SpeakAsyncCancelAll();
            synthesizer.Dispose();
        }
    }
}
