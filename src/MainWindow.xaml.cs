using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Shapes;
using BarracudaControl;
using BarracudaBattery;
using Forms=System.Windows.Forms;
using Drawing=System.Drawing;

namespace BarracudaStudio {
public partial class MainWindow:Window {
 static readonly Brush Accent=new SolidColorBrush(Color.FromRgb(68,214,44)), Dark=new SolidColorBrush(Color.FromRgb(22,24,26)), Muted=new SolidColorBrush(Color.FromRgb(138,142,149)), White=new SolidColorBrush(Color.FromRgb(234,235,237));
 readonly Canvas chart=new(){IsHitTestVisible=false}; static readonly CultureInfo Tr=CultureInfo.GetCultureInfo("tr-TR"); readonly string[] presetNames=new[]{"Varsayılan","Oyun","Müzik","Film","Özel"}.Select(Loc.T).ToArray();readonly byte[] presetValues={0,7,8,9,255};
 readonly int[] standbyValues={0,5,15,30,45,60};
 readonly string[] bands={"31","63","125","250","500","1K","2K","4K","8K","16K"};
 readonly List<Button> presetButtons=new(),standbyButtons=new();readonly Slider[] sliders=new Slider[10];readonly TextBlock[] values=new TextBlock[10];readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMinutes(6)};
 SurroundState? surroundState; bool routeBusy; int activePage; readonly Surround.OutputMeter outputMeter=new(); readonly DispatcherTimer visualTimer=new(){Interval=TimeSpan.FromMilliseconds(65)}; readonly double[] peaks=new double[42]; readonly Rectangle[] bars=new Rectangle[42]; double easedPeak; int visualTick; bool orbitRunning,testingAudio;float testPeak; readonly Forms.NotifyIcon tray;Drawing.Icon? batteryIcon;DeviceState? state;bool busy,closing,programmatic,lowNotified;
 readonly OverlayPreferences overlayPrefs=OverlayPreferences.Load();
 BatteryOverlay? overlay;
 Forms.ToolStripMenuItem? overlayMenu;
 DateTime? lastReading; int? displayedBattery; bool displayedEstimate; bool pollBlocked;
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr hIcon);
 public MainWindow(bool preview=false){
  InitializeComponent();LanguageButton.Content=Loc.English?"TR":"EN";StartupToggle.IsChecked=StartupPreference.Enabled;StartupToggle.Content=StartupToggle.IsChecked==true?"Açık":"Kapalı";
  foreach(var name in presetNames){int index=presetButtons.Count;var b=CreateTab(name.ToUpper(Loc.English?CultureInfo.InvariantCulture:Tr));b.Click+=async(_,_)=>await Apply(0x13,new[]{presetValues[index]});PresetPanel.Children.Add(b);presetButtons.Add(b);}
  foreach(var time in standbyValues){var b=CreateTab(time==0?Loc.T("KAPALI"):time+(Loc.English?" MIN":" DK"));b.Click+=async(_,_)=>await Apply(0x2c,new[]{(byte)time});StandbyPanel.Children.Add(b);standbyButtons.Add(b);}
  for(int i=0;i<10;i++){
   int j=i;EqGrid.ColumnDefinitions.Add(new ColumnDefinition());
   var col=new Grid{Margin=new Thickness(2,0,2,0)};col.RowDefinitions.Add(new RowDefinition{Height=new GridLength(29)});col.RowDefinitions.Add(new RowDefinition());col.RowDefinitions.Add(new RowDefinition{Height=new GridLength(29)});
   values[i]=new TextBlock{Text="—",HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=Accent,FontSize=13,FontWeight=FontWeights.SemiBold};
   col.Children.Add(values[i]);sliders[i]=new Slider{Style=(Style)FindResource("EqSlider"),Value=0,VerticalAlignment=VerticalAlignment.Stretch,HorizontalAlignment=HorizontalAlignment.Center,IsEnabled=false,ToolTip=bands[i]+" Hz"};
   System.Windows.Automation.AutomationProperties.SetName(sliders[i],bands[i]+" Hz");
   sliders[i].ValueChanged+=(_,_)=>{if(!programmatic){values[j].Text=FormatBand((int)sliders[j].Value);EqNote.Text=Loc.T("Kaydedilmemiş bant değişiklikleri.");DrawCurve();}};Grid.SetRow(sliders[i],1);col.Children.Add(sliders[i]);
   var label=new TextBlock{Text=bands[i]+" Hz",FontSize=11,Foreground=Muted,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};Grid.SetRow(label,2);col.Children.Add(label);Grid.SetColumn(col,i);EqGrid.Children.Add(col);
  }
  Grid.SetColumnSpan(chart,10); Panel.SetZIndex(chart,-1); EqGrid.Children.Add(chart); EqGrid.SizeChanged+=(_,_)=>DrawCurve();
  tray=new Forms.NotifyIcon{Icon=Drawing.SystemIcons.Application,Visible=!preview,Text="Barracuda Control"};var menu=new Forms.ContextMenuStrip();menu.Items.Add(Loc.T("Barracuda Control aç"),null,(_,_)=>Dispatcher.Invoke(ShowWindow));menu.Items.Add(Loc.T("Yenile"),null,async(_,_)=>await Read(true));overlayMenu=new Forms.ToolStripMenuItem(Loc.T("Ekranda pil göstergesi"),null,(_,_)=>Dispatcher.Invoke(()=>SetOverlay(!overlayPrefs.Visible)));menu.Items.Add(overlayMenu);menu.Items.Add(Loc.T("Çıkış"),null,(_,_)=>Dispatcher.Invoke(Close));tray.ContextMenuStrip=menu;tray.DoubleClick+=(_,_)=>Dispatcher.Invoke(ShowWindow);
  StateChanged+=(_,_)=>{if(WindowState==WindowState.Minimized)Hide();};
  timer.Tick+=async(_,_)=>await Read(false); InitializeVisuals(); visualTimer.Tick+=(_,_)=>UpdateVisuals();
  Loaded+=async(_,_)=>{Navigate(0); SetOverlay(overlayPrefs.Visible,false); await Read(true); visualTimer.Start();};
  SetEnabled();Loc.Apply(this);
 }
 Button CreateTab(string text)=>new(){Content=text,Style=(Style)FindResource("Tab")};
 void Navigate(int page){ activePage=page;
   OverviewView.Visibility=page==0?Visibility.Visible:Visibility.Collapsed;AudioView.Visibility=page==1?Visibility.Visible:Visibility.Collapsed;PowerView.Visibility=page==2?Visibility.Visible:Visibility.Collapsed;SurroundView.Visibility=page==3?Visibility.Visible:Visibility.Collapsed;
   PageTitle.Text=page==0?"Genel bakış":page==1?"Ses ve ekolayzır":page==2?"Güç ve cihaz":"7.1 Surround";
   PageSub.Text=page==0?"Kulaklığının canlı durumunu tek yerde izle.":page==1?"Kulaklığın üzerinde kayıtlı ses ayarlarını yönet.":page==2?"Enerji ve Bluetooth bildirim tercihlerini yönet.":"Sanal çevresel ses ve gerçek Windows çıkışı.";
   foreach(var b in new[]{NavOverview,NavAudio,NavPower,NavSurround}){b.Background=Brushes.Transparent;b.Foreground=Muted;}
   var selected=new[]{NavOverview,NavAudio,NavPower,NavSurround}[page];selected.Background=new SolidColorBrush(Color.FromRgb(39,50,36));selected.Foreground=Accent;if(page==1)Dispatcher.BeginInvoke(new Action(DrawCurve),DispatcherPriority.Loaded);AnimatePage(new[]{OverviewView,AudioView,PowerView,SurroundView}[page]);if(page==3)_=InspectSurround();SetOrbit(page==0);Loc.Apply(this);
 }
 void OverviewClick(object s,RoutedEventArgs e)=>Navigate(0);void AudioClick(object s,RoutedEventArgs e)=>Navigate(1);void PowerClick(object s,RoutedEventArgs e)=>Navigate(2);
 void TitleDrag(object s,MouseButtonEventArgs e){if(e.ChangedButton==MouseButton.Left&&e.ButtonState==MouseButtonState.Pressed){if(e.ClickCount==2){WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;}else if(WindowState==WindowState.Normal){try{DragMove();}catch(InvalidOperationException){}}}}
 void Minimize(object s,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
 void Maximize(object s,RoutedEventArgs e)=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
 void CloseWindow(object s,RoutedEventArgs e)=>Close();
 internal void ShowWindow(){Show();WindowState=WindowState.Normal;Activate();}
 internal void RequestExit(){Close();}
 void LanguageClick(object s,RoutedEventArgs e){try{Loc.Choose(!Loc.English);((App)Application.Current).RequestRestart();}catch(Exception ex){FooterStatus.Text=ex.Message;}}
 void StartupClick(object s,RoutedEventArgs e){try{StartupPreference.Set(StartupToggle.IsChecked==true);}catch(Exception ex){FooterStatus.Text=ex.Message;StartupToggle.IsChecked=StartupPreference.Enabled;}StartupToggle.Content=Loc.T(StartupToggle.IsChecked==true?"Açık":"Kapalı");}
 void ToggleOverlayClick(object s,RoutedEventArgs e)=>SetOverlay(!overlayPrefs.Visible);
 void SetOverlay(bool visible,bool persist=true){
   if(closing)return;
   overlayPrefs.Visible=visible;OverlayButton.Content=visible?"PİL GÖSTERGESİ  AÇIK":"PİL GÖSTERGESİ";
   Highlight(OverlayButton,visible);if(overlayMenu!=null)overlayMenu.Checked=visible;
   if(visible){
      overlay??=new BatteryOverlay(overlayPrefs,()=>SetOverlay(false),ShowWindow);
      SyncOverlay();overlay.Show();overlay.EnsureVisible();
   }else overlay?.Hide();
   Loc.Apply(this);if(persist)overlayPrefs.Save();UpdatePoll();
   if(persist&&visible&&!pollBlocked&&(!lastReading.HasValue||DateTime.Now-lastReading.Value>TimeSpan.FromSeconds(30)))_=Read(false);
 }
 void SyncOverlay(){if(overlay==null)return;overlay.UpdateReading(displayedBattery,displayedEstimate,state?.Cable,state?.Linked,lastReading,Loc.T(state?.Status??"")+(state?.Millivolts is int mv?" • "+mv+" mV":""));Loc.Apply(overlay);}
 void UpdatePoll(){
   if(closing||pollBlocked){timer.Stop();return;}
   var interval=overlayPrefs.Visible?TimeSpan.FromSeconds(displayedBattery.HasValue?30:90):TimeSpan.FromMinutes(6);
   if(timer.Interval!=interval)timer.Interval=interval;
   if(!timer.IsEnabled)timer.Start();
 }
 async void RefreshClick(object s,RoutedEventArgs e){await Read(true);if(activePage==3)await InspectSurround();}
 async void DndClick(object s,RoutedEventArgs e){if(!programmatic)await Apply(0x27,new[]{(byte)(DndToggle.IsChecked==true?1:0)});}
 void FlatClick(object s,RoutedEventArgs e){foreach(var slider in sliders)slider.Value=0;EqNote.Text=Loc.T("Düz EQ hazır. Kaydetmeden cihaz değişmez.");}
 async void ApplyEqClick(object s,RoutedEventArgs e)=>await Apply(0x15,sliders.Select(sl=>(byte)((int)sl.Value+5)).ToArray());
 void SetEnabled(){
  bool ready=!busy&&state?.Linked==true;
  RefreshButton.IsEnabled=!busy;
  foreach(var b in presetButtons)b.IsEnabled=ready&&state?.Preset!=null;
  foreach(var b in standbyButtons)b.IsEnabled=ready&&state?.Standby!=null;
  foreach(var sl in sliders)if(sl!=null)sl.IsEnabled=ready&&state?.Eq!=null;
  FlatButton.IsEnabled=ApplyEq.IsEnabled=ready&&state?.Eq!=null;DndToggle.IsEnabled=ready&&state?.Dnd!=null;Loc.Apply(this);
 }
 async Task Read(bool full){
  if(busy||closing)return;busy=true;SetEnabled();full=full||state?.Linked!=true||state?.Preset==null;FooterStatus.Text="Kulaklıktan veri okunuyor…";try{
   var current=await Task.Run(()=>Headset.Read(full));if(!full&&state!=null&&current.Linked==true&&current.Status.StartsWith("Bağlı"))current=current with {Preset=state.Preset,Eq=state.Eq,Dnd=state.Dnd,Standby=state.Standby};state=current;pollBlocked=current.Status.StartsWith("Veri yolu geri yüklenemedi")||current.Status.StartsWith("Güvenli veri yolu doğrulanamadı");Render(full||current.Linked!=true);FooterStatus.Text=Loc.T(current.Status);
  }catch(Exception ex){FooterStatus.Text="Okuma hatası: "+ex.Message;}finally{busy=false;SetEnabled();UpdatePoll();}
 }
 async Task Apply(byte parameter,byte[] value){
  if(busy||closing||state?.Linked!=true)return;busy=true;SetEnabled();FooterStatus.Text="Cihaza uygulanıyor…";
  try{
    var result=await Task.Run(()=>Headset.Write(parameter,value));state=await Task.Run(()=>Headset.Read(true));pollBlocked=state.Status.StartsWith("Veri yolu geri yüklenemedi")||state.Status.StartsWith("Güvenli veri yolu doğrulanamadı");Render(true);FooterStatus.Text=Loc.T(result);
  }catch(Exception ex){FooterStatus.Text="Ayar hatası: "+ex.Message;}finally{busy=false;SetEnabled();UpdatePoll();}
 }
 static string FormatBand(int n)=>n>0?"+"+n:n.ToString();
 void Render(bool renderSettings){
  if(state==null)return;var s=state;programmatic=true;try{
    int? battery=s.Battery;bool estimate=false;if(battery==null){battery=BatteryMath.Estimate(s.Millivolts,s.Cable);estimate=battery.HasValue;}
    string batteryText=battery==null?"—":(estimate?"≈":"")+battery+"%";HeroBattery.Text=PowerBattery.Text=batteryText;AnimateBattery(battery??0);
    string charge=s.Cable==true?"Şarj oluyor":s.Cable==false?"Pil ile çalışıyor":"Bilinmiyor";HeroCharging.Text=PowerCharging.Text=charge;
    string link=s.Linked==true?"Bağlı":s.Linked==false?"Bağlı değil":"Belirsiz";HomeLink.Text=link;HomeLink.Foreground=s.Linked==true?Accent:Muted;SideLink.Text=link.ToUpper(Tr);SideLink.Foreground=s.Linked==true?Accent:Muted;FooterDot.Fill=s.Linked==true?Accent:Muted;Pulse(FooterDot,s.Linked==true);
    string src=battery==null?"Pil verisi alınamadı.":estimate?"Pil değeri voltajdan tahmin edildi.":"Gerçek pil verisi • USB üzerinden okundu.";
    HeroHint.Text=src;PowerVoltage.Text=s.Millivolts!=null?"Voltaj • "+s.Millivolts+" mV":"Voltaj • —";
    lastReading=DateTime.Now;displayedBattery=battery;displayedEstimate=estimate;SyncOverlay();string stamp=lastReading.Value.ToString("HH:mm:ss");PowerLast.Text="Son veri • "+stamp;FooterTime.Text="Son senkronizasyon "+stamp+"  |  USB 1532:0552";
    int p=s.Preset==null?-1:Array.IndexOf(presetValues,(byte)s.Preset.Value);HomePreset.Text=p>=0?presetNames[p]:"—";PresetStatus.Text=p>=0?"AKTİF  /  "+presetNames[p].ToUpper(Loc.English?CultureInfo.InvariantCulture:Tr):"DOĞRULANAMADI";
    HomeStandby.Text=s.Standby==null?"—":s.Standby==0?"Kapalı":s.Standby+" dk";
    if(renderSettings){
      for(int i=0;i<presetButtons.Count;i++)Highlight(presetButtons[i],p==i);
      for(int i=0;i<standbyButtons.Count;i++)Highlight(standbyButtons[i],s.Standby==standbyValues[i]);
      for(int i=0;i<10;i++){if(s.Eq!=null){sliders[i].Value=s.Eq[i];values[i].Text=FormatBand(s.Eq[i]);}else values[i].Text="—";}
      EqNote.Text=s.Eq==null?"Kulaklıktan EQ değeri doğrulanmadı.":s.Preset==255?"Özel profil etkin. Değişiklikleri kaydet.":"Özel bantlar kayıtlı. Dinlemek için Özel profili seç.";
      DndToggle.IsChecked=s.Dnd==true;DndToggle.Content=s.Dnd==null?"Belirsiz":s.Dnd==true?"Açık":"Kapalı";DrawCurve();
    }
    UpdateTray(battery,s.Cable==true);if(battery!=null&&battery<=20&&s.Cable!=true&&!lowNotified){tray.ShowBalloonTip(4000,"Barracuda X","Pil seviyesi "+batteryText,Forms.ToolTipIcon.Warning);lowNotified=true;}else if(battery>20)lowNotified=false;
  }finally{programmatic=false;Loc.Apply(this);}
 }
 void DrawCurve(){
  if(chart.ActualWidth<20||chart.ActualHeight<60||state?.Eq==null||AudioView.Visibility!=Visibility.Visible)return;
  chart.Children.Clear();double w=chart.ActualWidth,h=chart.ActualHeight,top=47,bottom=h-47,center=(top+bottom)/2; if(bottom<=top)return;
  var guide=new SolidColorBrush(Color.FromArgb(75,105,112,110));for(int i=0;i<5;i++){double yy=top+(bottom-top)*i/4;chart.Children.Add(new Line{X1=8,Y1=yy,X2=w-8,Y2=yy,Stroke=guide,StrokeThickness=1,StrokeDashArray=new DoubleCollection{2,6}});}
  var points=new PointCollection();for(int i=0;i<10;i++){double x=(i+.5)*w/10;double y=bottom-(sliders[i].Value+5)*(bottom-top)/10;points.Add(new Point(x,y));}
  var shaded=new PointCollection(points);shaded.Add(new Point(points[points.Count-1].X,center));shaded.Add(new Point(points[0].X,center));var fill=new LinearGradientBrush(Color.FromArgb(47,68,214,44),Color.FromArgb(4,68,214,44),90);
  chart.Children.Add(new Polygon{Points=shaded,Fill=fill});chart.Children.Add(new Polyline{Points=points,Stroke=new SolidColorBrush(Color.FromArgb(140,68,214,44)),StrokeThickness=1.5,StrokeLineJoin=PenLineJoin.Round});
 }
 async void TestSoundClick(object s,RoutedEventArgs e){
  if(testingAudio||closing)return;testingAudio=true;testPeak=0;TestSound.IsEnabled=false;FooterStatus.Text="Düşük seviyeli stereo test sesi çalıyor…";try{await Task.Run(PlayTestTone);FooterStatus.Text=testPeak>0?"Ses sinyali doğrulandı · tepe "+Math.Round(testPeak*100)+"%":"Test sesi gönderildi; Windows meteri sinyal bildirmedi.";}catch(Exception ex){FooterStatus.Text="Ses testi hatası: "+ex.Message;}finally{testingAudio=false;TestSound.IsEnabled=true;}
 }
 static void PlayTestTone(){
  const int sampleRate=44100,total=sampleRate*2;using var stream=new System.IO.MemoryStream();using(var w=new System.IO.BinaryWriter(stream,System.Text.Encoding.ASCII,true)){
   w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+total*4);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)2);w.Write(sampleRate);w.Write(sampleRate*4);w.Write((short)4);w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(total*4);
   for(int i=0;i<total;i++){double t=(double)i/sampleRate,local=t%0.5;double fade=Math.Min(1,Math.Min(local/.08,(.5-local)/.12));double freq=t<.5?440:t<1?554:t<1.5?660:554;short a=(short)(Math.Sin(2*Math.PI*freq*t)*2500*Math.Max(0,fade));w.Write(a);w.Write(a);}
  }stream.Position=0;using var player=new System.Media.SoundPlayer(stream);player.PlaySync();
 }
 void InitializeVisuals(){
  for(int i=0;i<bars.Length;i++){bars[i]=new Rectangle{RadiusX=2,RadiusY=2,Fill=new SolidColorBrush(Color.FromRgb(42,70,43)),Width=4,Height=2};PeakCanvas.Children.Add(bars[i]);}
  SurroundPulse.RenderTransformOrigin=new Point(.5,.5);SurroundPulse.RenderTransform=new ScaleTransform(1,1);
 }
 void SetOrbit(bool active){
  if(!SystemParameters.ClientAreaAnimation)return;
  if(HeroHalo.RenderTransform is not RotateTransform rotate)return;
  if(active&&!orbitRunning){orbitRunning=true;rotate.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(0,360,TimeSpan.FromSeconds(30)){RepeatBehavior=RepeatBehavior.Forever});}
  else if(!active&&orbitRunning){orbitRunning=false;rotate.BeginAnimation(RotateTransform.AngleProperty,null);}
 }
 void UpdateVisuals(){
  if(!IsVisible||WindowState==WindowState.Minimized||(activePage!=0&&activePage!=3))return;
  float? sample=outputMeter.Sample();if(testingAudio&&sample.HasValue)testPeak=Math.Max(testPeak,sample.Value);visualTick++;easedPeak=sample.HasValue?Math.Max(sample.Value,easedPeak*.81):0;
  if(visualTick%4==0){PeakValue.Text=sample.HasValue?Math.Round(sample.Value*100)+"%":"—";PeakHint.Text=Loc.T(sample.HasValue?"Çıkış tepe sinyali · canlı ölçüm":"Windows çıkışı ölçülemiyor");SurroundSignalText.Text=Loc.T(sample.HasValue?Math.Round(sample.Value*100)+"% SİNYAL":"SİNYAL —");}
  if(activePage==0){
   for(int i=0;i<peaks.Length-1;i++)peaks[i]=peaks[i+1];peaks[peaks.Length-1]=Math.Sqrt(easedPeak);
   double width=PeakCanvas.ActualWidth,height=PeakCanvas.ActualHeight,step=width/bars.Length;
   if(width>20&&height>8)for(int i=0;i<bars.Length;i++){double v=peaks[i];double h=Math.Max(2,v*(height-2));var bar=bars[i];bar.Width=Math.Max(2,step-3);bar.Height=h;Canvas.SetLeft(bar,i*step+1);Canvas.SetTop(bar,(height-h)/2);byte green=(byte)(90+v*120);bar.Fill=new SolidColorBrush(Color.FromRgb((byte)(38+v*30),green,44));}
   if(SystemParameters.ClientAreaAnimation){HeroSignal.Opacity=.12+easedPeak*.65;HeroLed.Opacity=.55+easedPeak*.45;if(HeroSignal.RenderTransform is ScaleTransform scale){scale.ScaleX=scale.ScaleY=1+easedPeak*.045;}}
  }else if(activePage==3&&SystemParameters.ClientAreaAnimation){if(SurroundPulse.RenderTransform is ScaleTransform scale)scale.ScaleX=scale.ScaleY=1+easedPeak*.10;}
 }
 void SurroundClick(object s,RoutedEventArgs e)=>Navigate(3);
 static readonly Duration PageDuration=new(TimeSpan.FromMilliseconds(230));
 void AnimatePage(FrameworkElement view){
  if(!SystemParameters.ClientAreaAnimation){view.Opacity=1;return;}
  var trans=new TranslateTransform(0,18);view.RenderTransform=trans;
  var ease=new CubicEase{EasingMode=EasingMode.EaseOut};
  view.BeginAnimation(OpacityProperty,new DoubleAnimation(.0,1,PageDuration){EasingFunction=ease,FillBehavior=FillBehavior.Stop});
  trans.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(18,0,PageDuration){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.HoldEnd});
 }
 void AnimateBattery(int target){double old=BatteryProgress.Value;BatteryProgress.BeginAnimation(RangeBase.ValueProperty,null);BatteryProgress.Value=target;if(SystemParameters.ClientAreaAnimation&&old!=target)BatteryProgress.BeginAnimation(RangeBase.ValueProperty,new DoubleAnimation(old,target,TimeSpan.FromMilliseconds(650)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop});}
 void Pulse(FrameworkElement ele,bool active){ele.BeginAnimation(OpacityProperty,null);ele.Opacity=active?1:.35;if(active&&SystemParameters.ClientAreaAnimation)ele.BeginAnimation(OpacityProperty,new DoubleAnimation(.48,1,TimeSpan.FromSeconds(1.8)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever});}
 async Task InspectSurround(){if(routeBusy||closing)return;routeBusy=true;StereoRoute.IsEnabled=VirtualRoute.IsEnabled=false;try{surroundState=await Task.Run(Surround.Inspect);RenderSurround();}catch(Exception ex){SurroundHeadline.Text="Çıkışlar okunamadı";SurroundDescription.Text=ex.Message;}finally{routeBusy=false;RenderSurround();}}
 void RenderSurround(){
  var s=surroundState;if(s==null)return;OutputName.Text=s.DefaultName;
  VirtualRoute.IsEnabled=!routeBusy&&s.Virtual!=null;StereoRoute.IsEnabled=!routeBusy&&s.Physical!=null;RazerAppButton.Content=s.AppPath!=null?"RAZER 7.1'İ AÇ":"RAZER 7.1'İ EDİN";
  Highlight(VirtualRoute,s.VirtualSelected);Highlight(StereoRoute,s.StereoSelected);
  if(!string.IsNullOrEmpty(s.Error)){SurroundHeadline.Text="Çıkışlar okunamadı";SurroundDescription.Text=s.Error;}
  else if(s.VirtualSelected){SurroundHeadline.Text="7.1 çıkışı seçili";SurroundDescription.Text="Windows'un oyun ve medya çıkışı 7.1. Ses işleme durumunu Razer uygulamasında doğrula.";}
  else if(s.Virtual!=null){SurroundHeadline.Text="7.1 çıkışı hazır";SurroundDescription.Text="Razer sanal çıkışı algılandı. Uygulamada lisansı ve Barracuda X yönlendirmesini kontrol et.";}
  else if(s.SoftwareInstalled){SurroundHeadline.Text="Razer uygulaması bulundu";SurroundDescription.Text="7.1 ses çıkışı etkin değil veya kurulum tamamlanmamış.";}
  else{SurroundHeadline.Text="7.1 motoru kurulu değil";SurroundDescription.Text="Razer'ın resmi yazılımını kurup hesabınla etkinleştir. Oyun ve medya için gerçek 7.1 çıkışı oluşunca burada seçebilirsin.";}
  Pulse(SurroundPulse,s.VirtualSelected);SurroundHeadline.Foreground=s.Virtual!=null?Accent:Muted;Loc.Apply(this);
 }
 void RazerAppClick(object s,RoutedEventArgs e){try{Surround.Open(surroundState?.AppPath??"https://www.razer.com/71-surround-sound");RouteInfo.Text=surroundState?.AppPath!=null?"Razer uygulaması açıldı. İşleme durumunu oradan doğrula.":"Razer'ın resmi kurulum sayfası açıldı. Lisansı tamamlayınca Yenile."; }catch(Exception ex){RouteInfo.Text="Açılamadı: "+ex.Message;}}
 void SoundSettingsClick(object s,RoutedEventArgs e){try{Surround.Open("ms-settings:sound");RouteInfo.Text="Windows ses ayarları açıldı. Uzamsal ses için ilgili çıkışın özelliklerini kullan.";}catch(Exception ex){RouteInfo.Text="Ses ayarları açılamadı: "+ex.Message;}}
 async void StereoRouteClick(object s,RoutedEventArgs e)=>await RouteAudio(false);
 async void VirtualRouteClick(object s,RoutedEventArgs e)=>await RouteAudio(true);
 async Task RouteAudio(bool isSurround){if(routeBusy||closing)return;routeBusy=true;StereoRoute.IsEnabled=VirtualRoute.IsEnabled=false;RouteInfo.Text="Windows çıkışı kontrol ediliyor…";try{var message=await Task.Run(()=>Surround.Route(isSurround));surroundState=await Task.Run(Surround.Inspect);RouteInfo.Text=message;}catch(Exception ex){RouteInfo.Text=ex.Message;}finally{routeBusy=false;RenderSurround();}}
 static void Highlight(Button b,bool on){b.Background=on?new SolidColorBrush(Color.FromRgb(38,64,34)):new SolidColorBrush(Color.FromRgb(28,31,33));b.BorderBrush=on?Accent:new SolidColorBrush(Color.FromRgb(61,64,69));b.Foreground=on?Accent:White;}
 void UpdateTray(int? battery,bool charge){tray.Text=battery==null?"Barracuda Control: pil belirsiz":"Barracuda X: "+battery+"%";using var bitmap=new Drawing.Bitmap(32,32);using var g=Drawing.Graphics.FromImage(bitmap);g.Clear(Drawing.Color.Transparent);var color=charge?Drawing.Color.DeepSkyBlue:battery<=20?Drawing.Color.OrangeRed:Drawing.Color.FromArgb(68,214,44);using var pen=new Drawing.Pen(color,2);using var bg=new Drawing.SolidBrush(Drawing.Color.FromArgb(20,24,22));using var ink=new Drawing.SolidBrush(color);g.FillRectangle(bg,1,3,30,26);g.DrawRectangle(pen,3,5,25,21);g.FillRectangle(ink,29,11,2,9);using var font=new Drawing.Font("Segoe UI",11,Drawing.FontStyle.Bold,Drawing.GraphicsUnit.Pixel);using var fmt=new Drawing.StringFormat{Alignment=Drawing.StringAlignment.Center,LineAlignment=Drawing.StringAlignment.Center};g.DrawString(battery?.ToString()??"?",font,ink,new Drawing.RectangleF(3,6,25,20),fmt);var h=bitmap.GetHicon();try{using var temp=Drawing.Icon.FromHandle(h);var next=(Drawing.Icon)temp.Clone();var old=batteryIcon;batteryIcon=next;tray.Icon=next;old?.Dispose();}finally{DestroyIcon(h);}}
 protected override void OnClosing(CancelEventArgs e){if(busy||routeBusy){e.Cancel=true;timer.Stop();FooterStatus.Text=Loc.T("Cihaz işlemi tamamlanınca kapatabilirsin.");var wait=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};wait.Tick+=(_,_)=>{if(!busy&&!routeBusy){wait.Stop();Close();}};wait.Start();return;}closing=true;timer.Stop();visualTimer.Stop();overlayPrefs.Save();overlay?.Close();outputMeter.Dispose();tray.Visible=false;tray.Dispose();batteryIcon?.Dispose();base.OnClosing(e);}
 public void RenderPreview(string folder){
  System.IO.Directory.CreateDirectory(folder);state=new DeviceState("Bağlı",true,true,49,false,3801,0,new int[]{1,2,1,0,-1,0,1,2,1,0},false,15);Render(true);SetEnabled();
  var root=(FrameworkElement)Content;var size=new Size(1260,810);
  foreach(int page in new[]{0,1,2}){
   Navigate(page);FooterStatus.Text=Loc.English?"DEMO PREVIEW · sample telemetry":"TANITIM • örnek telemetri";
   root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();if(page==1)DrawCurve();
   var bitmap=new System.Windows.Media.Imaging.RenderTargetBitmap(1260,810,96,96,PixelFormats.Pbgra32);bitmap.Render(root);
   var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
   using var output=System.IO.File.Create(System.IO.Path.Combine(folder,(page==0?"overview":page==1?"equalizer":"power")+".png"));png.Save(output);
  }
  tray.Visible=false;
 }
}
}




