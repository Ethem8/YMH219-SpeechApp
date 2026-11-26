# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Ses ile metin arasında iki yönlü dönüşüm yapan bir Windows Forms uygulaması. Yazılan metin seçilen sesle sesli okunur. Mikrofondan alınan konuşma Windows konuşma tanıma altyapısıyla metne çevrilir.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 4

## Kullanılan teknolojiler

- C# / .NET 8 (`net8.0-windows`), Windows Forms
- **NuGet:** [`System.Speech`](https://www.nuget.org/packages/System.Speech) 8.0.0 (Windows'un yerleşik SAPI konuşma motoru)
  - `SpeechSynthesizer`: metinden sese
  - `SpeechRecognitionEngine` + `DictationGrammar`: sesten metne

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ethem8/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio 2022 ile açın. NuGet paketi ilk derlemede otomatik yüklenir.
3. **F5** ile çalıştırın.

Komut satırından: `dotnet run --project SpeechApp`

**Gereksinimler**
- Okutma için Windows'ta en az bir ses kurulu olmalı (Türkçe Windows'ta genelde "Microsoft Tolga" bulunur).
- Konuşma tanıma için bir mikrofon ve kurulu bir konuşma tanıyıcı gerekir (*Ayarlar → Zaman ve dil → Konuşma*). `System.Speech`'in masaüstü tanıyıcıları genelde İngilizce (en-US) gibi dillerde kurulu gelir. Uygulama kurulu tanıyıcıları listeler; Türkçe varsa onu, yoksa en-US'i seçer.
- Mikrofon izni: *Ayarlar → Gizlilik ve güvenlik → Mikrofon → Masaüstü uygulamalarının erişmesine izin ver*

## Özellikler

**Metinden Sese (Text-to-Speech)**
- `RichTextBox` içindeki metin sesli okutulur.
- **Okut**, **Duraklat / Devam Et**, **Durdur**, **Temizle** butonları
- Okunan kelime metinde sarı renkle vurgulanır (`SpeakProgress` olayı).
- *(İsteğe bağlı)* Ses seçimi, konuşma hızı (−10…10) ve ses düzeyi (0–100) ayarı
- *(İsteğe bağlı)* Metni `.txt` olarak kaydetme

**Sesten Metne (Speech-to-Text)**
- Tanıma dili seçimi, **Dinlemeye Başla** ve **Durdur**
- Mikrofondan alınan konuşma metin alanına eklenir. Konuşurken ara tahmin ("Duyulan: …") gösterilir.
- Mikrofon ses seviyesi göstergesi
- *(İsteğe bağlı)* Tanıma sonuçları **zaman damgası ve güven skoruyla** listelenir.
- *(İsteğe bağlı)* Tanınan metin, sonuç listesiyle birlikte `.txt` olarak kaydedilir.
- **Bu metni sesli okut →** butonu tanınan metni okutma sekmesine aktarıp okutur.

**Hata yönetimi ve geri bildirim**
- Mikrofon yoksa ya da izin verilmemişse, tanıyıcı kurulu değilse veya ses çıkışı başlatılamıyorsa uygulama çökmez. Kullanıcıya ne yapması gerektiğini anlatan bir mesaj gösterilir.
- Durum çubuğunda o an hangi işlemin aktif olduğu renkli olarak gösterilir: *Okunuyor*, *Okuma duraklatıldı*, *Dinleniyor* veya *yok*.
- Butonlar duruma göre etkin/pasif olur (ör. okuma yokken Duraklat pasiftir).

## Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `Speech/TextToSpeechService` | `SpeechSynthesizer` sarmalayıcısı. Okut/duraklat/devam/durdur, ses/hız/düzey, durum ve kelime ilerleme olayları. |
| `Speech/SpeechToTextService` | `SpeechRecognitionEngine` sarmalayıcısı. Başlat/durdur, tanıma, ara tahmin ve ses seviyesi olayları. |
| `Speech/TtsState` | `Idle`, `Speaking`, `Paused` |
| `Speech/RecognitionItem` | Tanınan metin, zamanı ve güven skoru |
| `Speech/SpeechAppException` | Kullanıcıya gösterilecek anlaşılır hata mesajları |
| `MainForm` | İki sekmeli arayüz. Servis olaylarını UI iş parçacığına aktarır (`BeginInvoke`). |

> Not: Duraklatılmış bir `SpeechSynthesizer` iptal edilmeden önce `Resume()` çağrılmalıdır. Aksi halde sonraki okutmalar duraklatılmış kalır. Ayrıca durdurulan eski okutmanın geç gelen `SpeakCompleted` olayı, yenisinin durumunu bozmasın diye o anki `Prompt` takip edilir.

## Ekran görüntüleri

| Metinden sese | Sesten metne |
|---|---|
| ![TTS](screenshots/tts.png) | ![STT](screenshots/stt.png) |

## Bilinen sınırlamalar / geliştirme notları

- `System.Speech` yalnızca Windows'ta çalışır.
- Türkçe masaüstü konuşma *tanıyıcısı* çoğu Windows sürümünde bulunmaz. Bu durumda en-US gibi kurulu bir dil kullanılır. Türkçe tanıma için Azure Speech gibi bulut servislerine geçilebilir.
- Dikte doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.

## Öğrenci

**İbrahim Ethem Erkan** · 240541010
