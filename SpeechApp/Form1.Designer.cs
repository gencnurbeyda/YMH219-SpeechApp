namespace SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpTts;
        private TextBox txtText;
        private Label lblVoice;
        private ComboBox cmbVoices;
        private Label lblRate;
        private TrackBar trkRate;
        private Label lblVolume;
        private TrackBar trkVolume;
        private Button btnSpeak;
        private Button btnPause;
        private Button btnStop;
        private Button btnSaveWav;
        private GroupBox grpStt;
        private Button btnListen;
        private CheckBox chkDictation;
        private ProgressBar pbAudio;
        private ListView lvCommands;
        private ColumnHeader colCommand;
        private ColumnHeader colDesc;
        private ListBox lstLog;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpTts = new GroupBox();
            txtText = new TextBox();
            lblVoice = new Label();
            cmbVoices = new ComboBox();
            lblRate = new Label();
            trkRate = new TrackBar();
            lblVolume = new Label();
            trkVolume = new TrackBar();
            btnSpeak = new Button();
            btnPause = new Button();
            btnStop = new Button();
            btnSaveWav = new Button();
            grpStt = new GroupBox();
            btnListen = new Button();
            chkDictation = new CheckBox();
            pbAudio = new ProgressBar();
            lvCommands = new ListView();
            colCommand = new ColumnHeader();
            colDesc = new ColumnHeader();
            lstLog = new ListBox();
            lblStatus = new Label();
            grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
            grpStt.SuspendLayout();
            SuspendLayout();
            //
            // grpTts
            //
            grpTts.Controls.Add(txtText);
            grpTts.Controls.Add(lblVoice);
            grpTts.Controls.Add(cmbVoices);
            grpTts.Controls.Add(lblRate);
            grpTts.Controls.Add(trkRate);
            grpTts.Controls.Add(lblVolume);
            grpTts.Controls.Add(trkVolume);
            grpTts.Controls.Add(btnSpeak);
            grpTts.Controls.Add(btnPause);
            grpTts.Controls.Add(btnStop);
            grpTts.Controls.Add(btnSaveWav);
            grpTts.Location = new Point(12, 12);
            grpTts.Size = new Size(400, 430);
            grpTts.Text = "Metin Okuma (Text-to-Speech)";
            //
            // txtText
            //
            txtText.Font = new Font("Segoe UI", 10F);
            txtText.Location = new Point(12, 25);
            txtText.Multiline = true;
            txtText.ScrollBars = ScrollBars.Vertical;
            txtText.Size = new Size(375, 170);
            txtText.Text = "Hello, this is a speech application written in C sharp.";
            //
            // lblVoice
            //
            lblVoice.AutoSize = true;
            lblVoice.Location = new Point(12, 208);
            lblVoice.Text = "Ses:";
            //
            // cmbVoices
            //
            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoices.Location = new Point(60, 205);
            cmbVoices.Size = new Size(327, 23);
            //
            // lblRate
            //
            lblRate.AutoSize = true;
            lblRate.Location = new Point(12, 245);
            lblRate.Text = "Hız: 0";
            //
            // trkRate
            //
            trkRate.Location = new Point(80, 238);
            trkRate.Maximum = 10;
            trkRate.Minimum = -10;
            trkRate.Size = new Size(307, 45);
            trkRate.TickFrequency = 2;
            trkRate.Value = 0;
            trkRate.Scroll += TrkRate_Scroll;
            //
            // lblVolume
            //
            lblVolume.AutoSize = true;
            lblVolume.Location = new Point(12, 295);
            lblVolume.Text = "Ses: 100";
            //
            // trkVolume
            //
            trkVolume.Location = new Point(80, 288);
            trkVolume.Maximum = 100;
            trkVolume.Size = new Size(307, 45);
            trkVolume.TickFrequency = 10;
            trkVolume.Value = 100;
            trkVolume.Scroll += TrkVolume_Scroll;
            //
            // btnSpeak
            //
            btnSpeak.BackColor = Color.LightSkyBlue;
            btnSpeak.Location = new Point(12, 345);
            btnSpeak.Size = new Size(90, 32);
            btnSpeak.Text = "Oku";
            btnSpeak.UseVisualStyleBackColor = false;
            btnSpeak.Click += BtnSpeak_Click;
            //
            // btnPause
            //
            btnPause.Location = new Point(108, 345);
            btnPause.Size = new Size(90, 32);
            btnPause.Text = "Duraklat";
            btnPause.Click += BtnPause_Click;
            //
            // btnStop
            //
            btnStop.Location = new Point(204, 345);
            btnStop.Size = new Size(90, 32);
            btnStop.Text = "Durdur";
            btnStop.Click += BtnStop_Click;
            //
            // btnSaveWav
            //
            btnSaveWav.Location = new Point(12, 385);
            btnSaveWav.Size = new Size(186, 32);
            btnSaveWav.Text = "WAV Olarak Kaydet";
            btnSaveWav.Click += BtnSaveWav_Click;
            //
            // grpStt
            //
            grpStt.Controls.Add(btnListen);
            grpStt.Controls.Add(chkDictation);
            grpStt.Controls.Add(pbAudio);
            grpStt.Controls.Add(lvCommands);
            grpStt.Controls.Add(lstLog);
            grpStt.Location = new Point(424, 12);
            grpStt.Size = new Size(400, 430);
            grpStt.Text = "Sesli Komut Algılama (Speech Recognition)";
            //
            // btnListen
            //
            btnListen.BackColor = Color.LightGreen;
            btnListen.Location = new Point(12, 25);
            btnListen.Size = new Size(150, 32);
            btnListen.Text = "Dinlemeyi Başlat";
            btnListen.UseVisualStyleBackColor = false;
            btnListen.Click += BtnListen_Click;
            //
            // chkDictation
            //
            chkDictation.AutoSize = true;
            chkDictation.Location = new Point(175, 32);
            chkDictation.Text = "Dikte modu (konuşulanı yaz)";
            chkDictation.CheckedChanged += ChkDictation_CheckedChanged;
            //
            // pbAudio
            //
            pbAudio.Location = new Point(12, 65);
            pbAudio.Size = new Size(375, 12);
            //
            // lvCommands
            //
            lvCommands.Columns.AddRange(new ColumnHeader[] { colCommand, colDesc });
            lvCommands.FullRowSelect = true;
            lvCommands.GridLines = true;
            lvCommands.Location = new Point(12, 85);
            lvCommands.Size = new Size(375, 180);
            lvCommands.View = View.Details;
            colCommand.Text = "Komut (söyleyin)";
            colCommand.Width = 150;
            colDesc.Text = "Açıklama";
            colDesc.Width = 210;
            //
            // lstLog
            //
            lstLog.Location = new Point(12, 275);
            lstLog.Size = new Size(375, 139);
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(12, 450);
            lblStatus.Text = "Durum: Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(836, 475);
            Controls.Add(grpTts);
            Controls.Add(grpStt);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sesli Komut ve Metin Okuma - YMH219";
            FormClosing += Form1_FormClosing;
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
