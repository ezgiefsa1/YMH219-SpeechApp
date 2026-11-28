# YMH219-SpeechApp — Speech-to-Text ve Text-to-Speech Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Ses ve metin arasında **çift yönlü dönüşüm** yapan bir Windows Forms uygulaması. Kullanıcı yazdığı metni **sesli okutabilir** (Text-to-Speech) ve mikrofondan söylediklerini **yazıya döktürebilir** (Speech-to-Text).

## Kullanılan Teknolojiler

- C# / .NET Framework 4.8
- Windows Forms
- `System.Speech` (.NET Framework ile gelen Windows konuşma kütüphanesi)
  - `System.Speech.Synthesis.SpeechSynthesizer` — metni seslendirme
  - `System.Speech.Recognition.SpeechRecognitionEngine` + `DictationGrammar` — konuşma tanıma
- `StreamWriter` (UTF-8) ile .txt dosyasına kaydetme
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `Form1` | Arayüz; butonları servis sınıflarına bağlar, aktif işlemi üstteki renkli şeritte gösterir |
| `TextToSpeechService` | `SpeechSynthesizer`'ı sarmalar: Oku, Duraklat/Devam Et, Durdur, ses ve hız seçimi |
| `SpeechToTextService` | `SpeechRecognitionEngine`'i sarmalar: mikrofonu dinler, tanınan cümleleri ve ses seviyesini olay (event) ile forma bildirir |
| `RecognitionEntry` | Tanınan tek bir sonucu tutar (zaman, metin, güven oranı) |
| `TranscriptFileWriter` | Tanınan metni ve zaman damgalı kayıtları .txt dosyasına yazar |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `YMH219-SpeechApp.slnx` dosyasını **Visual Studio 2026** ile açın (Visual Studio 2022 17.13 ve sonrası da açabilir).
3. **F5** ile çalıştırın.
4. **Konuşma tanıma için:** Windows'ta kurulu bir konuşma tanıyıcı gerekir. Yoksa *Ayarlar > Saat ve dil > Dil ve bölge > Dil ekle* bölümünden **English (United States)** dilini **Konuşma tanıma** özelliğiyle ekleyip bilgisayarı yeniden başlatın. Mikrofon izni *Ayarlar > Gizlilik > Mikrofon* bölümünden açık olmalıdır.

## Temel Özellikler

**Text-to-Speech**
- RichTextBox'a yazılan metni sesli okuma (**Oku**)
- **Duraklat / Devam Et**, **Durdur** ve **Temizle** butonları
- Bilgisayarda kurulu sesler arasından **ses seçimi** (Türkçe ses varsa otomatik seçilir)
- -10 ile 10 arasında **okuma hızı** ayarı

**Speech-to-Text**
- **Dinlemeyi Başlat / Durdur** ile mikrofondan sürekli dinleme
- Tanınan konuşma metin alanına eklenir
- Sonuçlar **zaman damgası ve güven oranıyla** listelenir (`[21:05:12] hello world (%87)`)
- Canlı **mikrofon ses seviyesi** göstergesi
- **TXT Kaydet** ile tanınan metni dosyaya kaydetme, **Temizle** ile silme

**Genel**
- Üstteki renkli şerit hangi işlemin aktif olduğunu gösterir (gri: Hazır, yeşil: Okunuyor, turuncu: Duraklatıldı, kırmızı: Dinleniyor)
- **Hata yönetimi:** mikrofon yoksa, tanıyıcı kurulu değilse veya dosya kaydedilemezse uygulama kapanmaz; kullanıcıya anlaşılır bir mesaj gösterilir
- `SpeakAsync` ve `RecognizeAsync` sayesinde arayüz donmaz

## Ekran Görüntüleri

### Metnin sesli okunması
![Sesli okuma](screenshots/okuma.png)

### Konuşma tanıyıcı bulunamadığında hata mesajı
![Konuşma tanıma hatası](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` yalnızca bilgisayarda kurulu masaüstü tanıyıcılarını kullanır. Windows'ta **Türkçe masaüstü konuşma tanıyıcısı bulunmadığı** için konuşma tanıma İngilizce gibi desteklenen bir dilde çalışır.
- Türkçe ses kurulu değilse metin İngilizce sesle (ör. Microsoft Zira) okunur ve Türkçe telaffuz bozuk olabilir.
- Dikte modunda tanıma doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Okuma ve dinleme aynı anda yapılırsa hoparlör sesi mikrofona karışabilir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
