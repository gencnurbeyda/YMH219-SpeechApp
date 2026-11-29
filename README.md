# YMH219 - Speech App

C# Windows Forms ile geliştirilmiş sesli komut algılama ve metin okuma uygulaması.

## Özellikler
### Metin Okuma (Text-to-Speech)
- `System.Speech.Synthesis.SpeechSynthesizer` ile yazılan metni sesli okuma
- Yüklü sesler arasında seçim, hız ve ses seviyesi ayarı
- Duraklat / devam et / durdur
- Okunan metni `.wav` dosyası olarak kaydetme

### Sesli Komut (Speech Recognition)
- `System.Speech.Recognition.SpeechRecognitionEngine` ile mikrofondan komut algılama
- Desteklenen komutlar: `hello`, `what time is it`, `what is the date`, `read text`, `clear text`,
  `open notepad`, `open calculator`, `change color`, `stop listening`, `close application`
- Dikte modu: konuşulanları metin kutusuna yazar
- Mikrofon ses seviyesi göstergesi ve işlem günlüğü

> Windows'ta yüklü konuşma tanıma motoru genellikle İngilizce olduğu için komutlar İngilizcedir.
> Ayarlar > Saat ve Dil > Konuşma bölümünden dil paketi yüklenebilir.

## Çalıştırma
Visual Studio 2022 ile `SpeechApp.sln` dosyasını açıp **F5** ile çalıştırın (.NET 8, Windows).
`System.Speech` NuGet paketi otomatik olarak yüklenir.
