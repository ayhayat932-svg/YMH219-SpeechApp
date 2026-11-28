# YMH219-SpeechApp

**Nesne Tabanlı Programlama – 6. Ödev: Speech-to-Text ve Text-to-Speech Uygulaması**

Ses ile metin arasında iki yönlü dönüşüm yapan bir Windows Forms uygulaması.
Kullanıcı yazdığı metni sesli okutabilir, mikrofondan söylediklerini de metne dönüştürebilir.

## Projenin Amacı

- Windows Forms olaylarını (event) ve giriş kontrollerini kullanmak
- .NET konuşma kütüphanesi (`System.Speech`) ile ses sentezi ve konuşma tanıma yapmak
- Kaynak yönetimi (`IDisposable`, `Dispose`) ve hata kontrolünü uygulamak
- Metin alanları, butonlar ve durum göstergeleriyle kullanıcıya geri bildirim vermek

## Özellikler

### Text-to-Speech (Metni Sesli Okuma)
- RichTextBox içindeki metni sesli okur
- **Başlat**, **Duraklat / Devam Et**, **Durdur** ve **Temizle** butonları
- Ses seçimi (sistemde yüklü sesler) ve okuma hızı ayarı (-10 … +10)
- O anda okunan kelime sarı renkle vurgulanır
- Okuma sırasında metin alanı kilitlenir, butonlar duruma göre etkin/pasif olur

### Speech-to-Text (Konuşmayı Metne Dönüştürme)
- Mikrofondan alınan konuşma sürekli dikte modunda metin alanına eklenir
- Tanıma dili seçimi (sistemde yüklü tanıma motorları)
- Canlı mikrofon seviyesi göstergesi ve "Algılanıyor: …" ara sonuç satırı
- Her tanıma sonucu **zaman damgası** ve güven oranıyla geçmiş listesine eklenir
- Dönüştürülen metni **.txt dosyasına kaydetme** (UTF-8)

### Hata Kontrolü ve Geri Bildirim
- Mikrofon yoksa veya erişim izni kapalıysa anlaşılır bir hata mesajı gösterilir
- Konuşma tanıma motoru / ses sentezleyici yüklü değilse kullanıcı uyarılır ve ilgili bölüm devre dışı kalır
- Dinleme sırasında mikrofon çıkarılırsa hata yakalanır ve bildirilir
- Her iki bölümün aktif işlemi (Hazır, Okunuyor, Duraklatıldı, Dinleniyor, Durduruldu…) hem bölüm içinde
  hem de alttaki durum çubuğunda renkli olarak gösterilir

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü kullanıcı arayüzü |
| System.Speech (NuGet) | `SpeechSynthesizer` (TTS) ve `SpeechRecognitionEngine` + `DictationGrammar` (STT) |
| Git / GitHub | Sürüm kontrolü |

## Proje Yapısı

```
YMH219-SpeechApp/
├── Program.cs                     # Giriş noktası
├── MainForm.cs / .Designer.cs     # Ana pencere ve durum çubuğu
├── TextToSpeechPanel.cs / .Designer.cs   # Metni sesli okuma bölümü
├── SpeechToTextPanel.cs / .Designer.cs   # Konuşma tanıma bölümü
├── screenshots/                   # README ekran görüntüleri
└── YMH219-SpeechApp.csproj
```

## Çalıştırma Adımları

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), mikrofon ve hoparlör.

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/ayhayat932-svg/YMH219-SpeechApp.git
   cd YMH219-SpeechApp
   ```
2. Derleyip çalıştırın:
   ```bash
   dotnet run
   ```
   veya `YMH219-SpeechApp.csproj` dosyasını Visual Studio ile açıp **F5** ile başlatın.
3. **Text-to-Speech:** Sol taraftaki metin alanına yazın, ses ve hızı seçip **Başlat**'a basın.
4. **Speech-to-Text:** Sağ tarafta tanıma dilini seçip **Başlat**'a basın ve konuşun. Bitirince **Durdur**'a basın,
   isterseniz **Kaydet** ile metni `.txt` olarak kaydedin.

> **Not:** Konuşma tanıma, Windows'ta yüklü konuşma dillerini kullanır (çoğu sistemde *English (United States)*).
> Başka bir dil için *Ayarlar > Saat ve dil > Konuşma* bölümünden dil paketi yüklenebilir.
> Mikrofon izni için *Ayarlar > Gizlilik ve güvenlik > Mikrofon* altında masaüstü uygulamalarına izin verilmelidir.

## Ekran Görüntüleri

### Text-to-Speech – metin okunurken (okunan kelime vurgulanıyor)
![Text-to-Speech](screenshots/text-to-speech.png)

### Speech-to-Text – mikrofon dinlenirken (zaman damgalı tanıma geçmişi)
![Speech-to-Text](screenshots/speech-to-text.png)
