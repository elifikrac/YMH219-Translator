# YMH219 - Çok Dilli Çeviri Uygulaması (API)

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen Windows Forms uygulaması. Kullanıcının girdiği metin, seçilen kaynak ve hedef dile göre bir çeviri web servisine (API) asenkron olarak gönderilir ve dönen JSON cevabı çözümlenerek çeviri arayüzde gösterilir.

## Kullanılan Teknolojiler
- C# / .NET 10, Windows Forms (TextBox, ComboBox, Button, Label, MessageBox)
- `HttpClient` ile web API çağrısı
- `async` / `await` ile asenkron programlama (istek sürerken arayüz donmaz)
- `System.Text.Json` (`JsonDocument`) ile JSON çözümleme
- Harici NuGet paketi kullanılmamıştır.

## Kullanılan API
- **MyMemory Translation API**: https://mymemory.translated.net
- Ücretsiz ve **anahtarsız** bir API seçilmiştir; bu nedenle repoda gizli tutulması gereken bir API anahtarı yoktur.
- İstek biçimi: `https://api.mymemory.translated.net/get?q=METİN&langpair=tr|en`

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-Translator.git`
2. `Translator.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın (internet bağlantısı gereklidir).
4. Kaynak ve hedef dili seçin, metni yazın ve **Çevir**'e basın.

## Temel Özellikler
- 8 dil arasından kaynak ve hedef dil seçimi (ComboBox).
- API'ye asenkron istek; istek sürerken "Çevriliyor..." bilgisi gösterilir ve buton geçici olarak kapatılır.
- Çeviri sonucu ve eşleşme oranı arayüzde gösterilir.
- Metin boyutu API sınırına (500 bayt) göre canlı olarak gösterilir.
- İnternet yokken, servis hata verdiğinde, zaman aşımında, günlük kota dolduğunda veya geçersiz girişte anlaşılır bir mesaj gösterilir; uygulama kapanmaz.
- Çeviri işlemleri ayrı bir servis sınıfında (`CeviriServisi`) kapsüllenmiştir.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Dil` | Dil adı ve API kodu; seçilebilir dil listesi |
| `CeviriSonucu` | Çevrilen metin ve eşleşme oranı |
| `CeviriServisi` | HttpClient ile API'ye istek gönderir, JSON cevabını çözümler, hataları anlaşılır mesajlara çevirir |
| `Form1` | Arayüz ve kullanıcı etkileşimi |

## Ekran Görüntüleri
**Başarılı çeviri**

![Çeviri](screenshots/ceviri.png)

**İnternet bağlantısı yokken hata mesajı**

![Hata](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Ücretsiz servis tek istekte en fazla 500 bayt metin kabul eder ve günlük kullanım kotası vardır.
- Çeviri kalitesi servise bağlıdır; bazı ifadeler birebir çevrilebilir.
- Çeviri geçmişi, dosyaya kaydetme ve sesli okuma eklenmemiştir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010