using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BarracudaStudio;
internal static class Loc {
 public static bool English {get;private set;}
 static string PathFile=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BarracudaControl","language.txt");
 public static void Load(string[] args){
   English=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="tr";
   try {var saved=File.Exists(PathFile)?File.ReadAllText(PathFile).Trim():"";if(saved=="en"||saved=="tr")English=saved=="en";}catch(IOException){}catch(UnauthorizedAccessException){}
   if(args.Contains("--english"))English=true;if(args.Contains("--turkish"))English=false;
 }
 public static void Choose(bool en){Directory.CreateDirectory(Path.GetDirectoryName(PathFile)!);File.WriteAllText(PathFile,en?"en":"tr");}
 static readonly Dictionary<string,string> Words=new(StringComparer.Ordinal){
        ["◈   7.1 Surround"]="◈   7.1 Surround",
        ["▣   Genel bakış"]="▣   Overview",
        ["≋   Ses ve ekolayzır"]="≋   Audio & EQ",
        ["◉   Güç ve cihaz"]="◉   Power & device",
        ["⟳  YENİLE"]="⟳  REFRESH",
        ["10 BANTLI EKOLAYZIR"]="10-BAND EQUALIZER",
        ["7.1 ÇIKIŞINA GEÇ"]="SWITCH TO 7.1",
        ["Bağımsız kulaklık kontrolü."]="Independent headset control.",
        ["BAĞLANTI"]="CONNECTION",
        ["Bağlı Bluetooth cihazından gelen bildirimleri sustur."]="Mute notifications from the connected Bluetooth device.",
        ["Bilinmiyor"]="Unknown",
        ["CANLI SES SİNYALİ"]="LIVE AUDIO SIGNAL",
        ["CİHAZLARIM"]="MY DEVICES",
        ["Düzleştir"]="Flatten",
        ["Genel bakış"]="Overview",
        ["Güç ayarları  →"]="Power settings  →",
        ["Kapalı"]="Off",
        ["KONTROL EDİLİYOR"]="CHECKING",
        ["Kontrol ediliyor…"]="Checking…",
        ["KONTROL PANELİ"]="CONTROL PANEL",
        ["Kulaklığın kendi EQ değerleri · göreli düzey"]="Headset EQ values · relative level",
        ["Kulaklığının canlı durumunu tek yerde izle."]="Monitor your headset status in one place.",
        ["Kulaklık kontrol ediliyor…"]="Checking the headset…",
        ["Kulaklık kullanılmadığında ne kadar süre sonra kapanacağını seç."]="Choose when the idle headset powers off.",
        ["Kulaklık pil yüzdesini ekranda göster veya gizle"]="Show or hide the headset battery overlay",
        ["Kulaklık üzerinde kayıtlı profili seç."]="Select a profile stored on the headset.",
        ["Kulaklıktan veri okunuyor…"]="Reading headset data…",
        ["NASIL ÇALIŞIR?"]="HOW IT WORKS",
        ["OTOMATİK KAPANMA"]="AUTO POWER-OFF",
        ["Oyun ve medya çıkışı değişir. İletişim ayarlarına dokunulmaz."]="Changes game/media playback. Communications settings are unchanged.",
        ["ÖZEL EQ KAYDET"]="SAVE CUSTOM EQ",
        ["Özel profili kullanmak için bantları kaydet."]="Save the bands to use the custom profile.",
        ["PİL DÜZEYİ"]="BATTERY LEVEL",
        ["PİL GÖSTERGESİ"]="BATTERY OVERLAY",
        ["PİL GÖSTERGESİ  AÇIK"]="OVERLAY ON",
        ["PİL SEVİYESİ"]="BATTERY LEVEL",
        ["RAHATSIZ ETMEYİN"]="DO NOT DISTURB",
        ["RAZER 7.1'İ EDİN"]="GET RAZER 7.1",
        ["RAZER 7.1'İ AÇ"]="OPEN RAZER 7.1",
        ["Sanal 7.1 ses, kulaklığın içinde değil Razer'ın bilgisayardaki lisanslı ses motorunda işlenir. Çıkış seçimi tek başına 7.1 işlemenin etkin olduğunu kanıtlamaz. Razer uygulamasında Barracuda X hedefini seçip etkinleştir."]="Virtual 7.1 is processed by Razer's licensed PC audio engine, not inside the headset. Selecting its endpoint alone does not verify that processing is enabled. Select and activate Barracuda X in the official Razer app.",
        ["SANAL SES"]="VIRTUAL SOUND",
        ["SES AYARLARI"]="SOUND SETTINGS",
        ["Ses ayarları  →"]="Audio settings  →",
        ["SES PROFİLİ"]="SOUND PROFILE",
        ["SES TESTİ"]="SOUND TEST",
        ["Son veri —"]="Last reading —",
        ["STEREO ÇIKIŞ"]="STEREO OUTPUT",
        ["ŞARJ DURUMU"]="POWER STATUS",
        ["Voltaj —"]="Voltage —",
        ["WINDOWS ÇIKIŞI"]="WINDOWS OUTPUT",
        ["WINDOWS SONIC AYARLARI"]="WINDOWS SONIC SETTINGS",
        ["Windows çıkışı · tepe değeri"]="Windows output · peak level",
        ["Windows ses çıkışlarını kontrol ediyoruz."]="Checking Windows playback endpoints.",
        ["Yerel USB kontrolü • 2.1"]="Local USB control • 2.1",
        ["7.1 çıkışı hazır"]="7.1 endpoint ready",
        ["7.1 çıkışı seçili"]="7.1 endpoint selected",
        ["7.1 motoru kurulu değil"]="7.1 engine not installed",
        ["7.1 ses çıkışı etkin değil veya kurulum tamamlanmamış."]="The 7.1 endpoint is disabled or setup is incomplete.",
        ["Açık"]="On",
        ["Açılamadı: "]="Could not open: ",
        ["AKTİF  /  "]="ACTIVE  /  ",
        ["Ayar hatası: "]="Settings error: ",
        ["Bağlı"]="Connected",
        ["Bağlı değil"]="Disconnected",
        ["BAĞLI"]="CONNECTED",
        ["BAĞLI DEĞİL"]="DISCONNECTED",
        ["BELİRSİZ"]="UNKNOWN",
        ["Barracuda Control aç"]="Open Barracuda Control",
        ["Barracuda Control: pil belirsiz"]="Barracuda Control: battery unknown",
        ["Belirsiz"]="Unknown",
        ["Cihaz işlemi tamamlanınca kapatabilirsin."]="Closing after the device operation finishes…",
        ["Cihaza uygulanıyor…"]="Applying to the device…",
        ["Çıkış"]="Exit",
        ["Çıkış tepe sinyali · canlı ölçüm"]="Output peak · live measurement",
        ["Çıkışlar okunamadı"]="Could not read outputs",
        ["DOĞRULANAMADI"]="UNVERIFIED",
        ["Düşük seviyeli stereo test sesi çalıyor…"]="Playing a quiet stereo test tone…",
        ["Düz EQ hazır. Kaydetmeden cihaz değişmez."]="Flat EQ ready. Save to change the device.",
        ["Ekranda pil göstergesi"]="Battery overlay",
        ["Enerji ve Bluetooth bildirim tercihlerini yönet."]="Manage power and Bluetooth notification preferences.",
        ["Gerçek pil verisi • USB üzerinden okundu."]="Device-reported battery • read via USB.",
        ["Güç ve cihaz"]="Power & device",
        ["Güvenli veri yolu doğrulanamadı"]="Could not verify the safe device route",
        ["Kaydedilmemiş bant değişiklikleri."]="Unsaved band changes.",
        ["Kulaklığın üzerinde kayıtlı ses ayarlarını yönet."]="Manage audio settings stored on the headset.",
        ["Kulaklıktan EQ değeri doğrulanmadı."]="Headset EQ could not be verified.",
        ["Müzik"]="Music",
        ["Film"]="Movie",
        ["Oyun"]="Game",
        ["Özel"]="Custom",
        ["Varsayılan"]="Default",
        ["Okuma hatası: "]="Read error: ",
        ["Özel bantlar kayıtlı. Dinlemek için Özel profili seç."]="Custom bands are stored. Select Custom to listen.",
        ["Özel profil etkin. Değişiklikleri kaydet."]="Custom profile enabled. Save changes.",
        ["Pil ile çalışıyor"]="On battery",
        ["Pil seviyesi "]="Battery level ",
        ["Pil verisi alınamadı."]="Battery data unavailable.",
        ["Pil değeri voltajdan tahmin edildi."]="Estimated from battery voltage.",
        ["Razer sanal çıkışı algılandı. Uygulamada lisansı ve Barracuda X yönlendirmesini kontrol et."]="Razer virtual endpoint detected. Check its license and Barracuda X target in the official app.",
        ["Razer uygulaması açıldı. İşleme durumunu oradan doğrula."]="Opened Razer app. Verify processing there.",
        ["Razer uygulaması bulundu"]="Razer app found",
        ["Razer'ın resmi kurulum sayfası açıldı. Lisansı tamamlayınca Yenile."]="Official Razer installation page opened. Refresh once activated.",
        ["Razer'ın resmi yazılımını kurup hesabınla etkinleştir. Oyun ve medya için gerçek 7.1 çıkışı oluşunca burada seçebilirsin."]="Install and activate Razer's official software. Select its 7.1 endpoint when available.",
        ["Sanal çevresel ses ve gerçek Windows çıkışı."]="Virtual surround and actual Windows playback endpoint.",
        ["Ses ayarları açılamadı: "]="Sound settings could not open: ",
        ["Ses sinyali doğrulandı · tepe "]="Audio signal verified · peak ",
        ["Ses testi hatası: "]="Sound test error: ",
        ["Ses ve ekolayzır"]="Audio & EQ",
        ["SİNYAL —"]="SIGNAL —",
        ["Son senkronizasyon "]="Last sync ",
        ["Son veri • "]="Last reading • ",
        ["Şarj oluyor"]="Cable connected",
        ["Test sesi gönderildi; Windows meteri sinyal bildirmedi."]="Test tone sent; Windows meter reported no signal.",
        ["Voltaj • "]="Voltage • ",
        ["Voltaj • —"]="Voltage • —",
        ["Windows çıkışı kontrol ediliyor…"]="Checking Windows playback endpoint…",
        ["Windows çıkışı ölçülemiyor"]="Windows output cannot be measured",
        ["Windows ses ayarları açıldı. Uzamsal ses için ilgili çıkışın özelliklerini kullan."]="Windows Sound settings opened. Use the endpoint properties for spatial sound.",
        ["Windows'un oyun ve medya çıkışı 7.1. Ses işleme durumunu Razer uygulamasında doğrula."]="Game and media output is 7.1. Verify audio processing in the Razer app.",
        ["Yenile"]="Refresh",
        ["KAPALI"]="OFF",
        [" DK"]=" MIN",
        [" dk"]=" min",
        ["Pil • "]="Battery • ",
        ["Şarj • "]="Cable • ",
        ["Pil verisi yok"]="No battery reading",
        ["Kontrol panelini aç"]="Open control panel",
        ["Konumu sıfırla"]="Reset position",
        ["Gizle"]="Hide",
        ["Kulaklıktan pil verisi bekleniyor"]="Waiting for headset battery data",
        ["Sürükle: taşı • Çift tık: panel • Sağ tık: seçenekler"]="Drag: move • Double-click: panel • Right-click: options",
        ["Pil •"]="Battery •",
        ["USB dongle bulunamadı"]="USB dongle not detected",
        ["Kulaklık bağlı değil"]="Headset disconnected",
        ["Bağlantı doğrulanamadı"]="Link unverified",
        ["Birden fazla kontrol arayüzü — işlem yapılmadı"]="Multiple control interfaces; no operation performed",
        ["Veri okunamadı"]="No data read",
        ["Veri yolu açılmadı"]="Could not open the data route",
        ["Bağlı — pil yanıtı yok"]="Connected — no battery response",
        ["Veri yolu geri yüklenemedi — dongle'ı yeniden tak"]="Could not restore device route; reconnect dongle",
        ["Ayar kaydedildi ve kulaklıktan doğrulandı."]="Setting saved and verified on headset.",
        ["Ayar doğrulanamadı; tekrar denenmedi."]="Setting not verified; not retried.",
        ["Mevcut ayar okunamadı; değişiklik yapılmadı."]="Could not read existing setting; no change made.",
        ["Kulaklık değişikliği onaylamadı; tekrar denenmedi."]="Headset did not confirm change; not retried.",
        ["Dongle doğrulanamadı"]="Dongle not verified",
        ["Veri yolu güvenli değil"]="Unsafe data route",
        ["Kulaklık bağlantısı doğrulanmadı"]="Headset link not verified",
        ["Geçersiz ayar"]="Invalid setting",
        ["Windows ile başlat"]="Launch at Windows sign-in",
        ["Yalnızca sistem tepsisinde başlar; isteğe bağlıdır."]="Starts in the tray; optional.",
        ["Bağımsız uygulama • Razer ile resmi bağlantısı yoktur."]="Independent app • not affiliated with Razer.",
 };
 public static string T(string s){
   if(!English||string.IsNullOrEmpty(s))return s;
   if(Words.TryGetValue(s,out var exact))return exact;
   foreach(var pair in Words.OrderByDescending(x=>x.Key.Length)){
      if(pair.Key.EndsWith(" ")&&s.StartsWith(pair.Key,StringComparison.Ordinal))return pair.Value+s[pair.Key.Length..];
   }
   if(s.EndsWith(" dk",StringComparison.Ordinal))return s[..^3]+" min";
   if(s.EndsWith(" DK",StringComparison.Ordinal))return s[..^3]+" MIN";
   if(s.EndsWith("% SİNYAL",StringComparison.Ordinal))return s.Replace("% SİNYAL","% SIGNAL");
   if(s.StartsWith("AKTİF  /  ",StringComparison.Ordinal))return s.Replace("AKTİF  /  ","ACTIVE  /  ");
   return s;
 }
 public static void Apply(DependencyObject root){
   if(!English)return;
   if(root is TextBlock text){var v=T(text.Text);if(v!=text.Text)text.Text=v;}
   if(root is ContentControl control&&control.Content is string s){var v=T(s);if(v!=s)control.Content=v;}
   if(root is FrameworkElement fe&&fe.ToolTip is string tip){var translated=string.Join("\n",tip.Split('\n').Select(T));if(translated!=tip)fe.ToolTip=translated;}
   foreach(var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>().ToArray())Apply(child);
 }
}
