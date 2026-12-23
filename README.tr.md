# Barracuda Control

[English README](README.md) · [Sürüm geçmişi](CHANGELOG.md) · [MIT lisansı](LICENSE)

Razer Barracuda X (2022) için bağımsız Windows kontrol paneli. Kulaklığın pil durumunu ve yerleşik ayarlarını desteklenen USB alıcısı üzerinden tek uygulamada yönetmeyi amaçlar.

![Barracuda Control ana ekran](docs/overview-tr.png)

*Örnek verilerle hazırlanmış arayüz önizlemesi.*

## Özellikler

- Kulaklığın bildirdiği pil yüzdesi, kablo durumu ve voltaj; yüzdelik bilgi alınamazsa uygun koşullarda açıkça işaretlenen yaklaşık voltaj tahmini.
- Sürüklenebilen küçük masaüstü pil göstergesi, konum hafızası ve sistem tepsisi.
- Yerleşik ses profilleri, 10 bantlı EQ, rahatsız etmeme ve otomatik kapanma.
- Windows ses çıkışı seçimi ve seviye görselleştirmesi. Razer 7.1 entegrasyonu ayrı kurulan, lisanslı resmi motoru gerektirir.
- Türkçe/İngilizce arayüz, isteğe bağlı Windows başlangıcı ve kaldırma desteği.

## Kurulum

Windows 10/11 x64 ve 1532:0552 kimlikli Barracuda X (2022) 2.4 GHz alıcı gerekir. Diğer modeller test edilmemiştir.

1. GitHub'daki Releases bölümünden `BarracudaControl-2.1.0-Setup-x64.exe` dosyasını indir.
2. Aynı sürümdeki `SHA256SUMS.txt` ile dosyanın SHA-256 değerini doğrula.
3. Kurulum sihirbazını çalıştır ve Başlat menüsünden uygulamayı aç.

.NET çalışma zamanı pakete dahildir; yönetici yetkisi gerektirmez. Kurulum dijital olarak imzalı değildir. Yeni sürücü, firmware veya sistem hizmeti kurulmaz. Eski taşınabilir sürüm açıksa sistem tepsisinden kapat.

![EQ ekranı](docs/equalizer-tr.png)

## Bilinmesi gerekenler

Pil yüzdesi kulaklığın kendi bildirdiği değerdir; bir süre değişmemesi tek başına sorun anlamına gelmez. Kablo durumu şarjın tamamlandığını göstermez. EQ ve güç ayarları yerleşik cihaz ayarlarıdır; yazma işlemleri kulaklıktan geri okunarak doğrulanır. Kulaklık tamamen kapatılıp açıldıktan sonraki kalıcılık ayrıca doğrulanmamıştır.

7.1 motoru bu paketle dağıtılmaz; etkin lisansa sahip ayrı resmi uygulamaya bağlıdır. Diğer donanımlar ve uzun süreli kopma davranışı doğrulanmamıştır.

Kaynak, derleme ve teknik ayrıntılar için [İngilizce README](README.md) ve [teknik dokümana](docs/technical-overview.md) bak.

Bu proje Razer ile bağlantılı veya Razer tarafından onaylanmış değildir. İlgili ürün adları yalnızca uyumluluğu belirtmek için kullanılır.

## Projeye destek ol

Uygulama ücretsiz ve açık kaynaklıdır. [GitHub'da yıldız vererek](https://github.com/aydinesref/barracuda-control), [hata bildirerek](https://github.com/aydinesref/barracuda-control/issues) veya katkıda bulunarak projeyi destekleyebilirsin. Maddi destek henüz etkin değil.
