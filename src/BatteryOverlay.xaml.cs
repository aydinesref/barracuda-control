using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Interop;
using System.Runtime.InteropServices;

namespace BarracudaStudio;
public partial class BatteryOverlay:Window {
 readonly OverlayPreferences preferences;
 readonly Action hide,open;
 int? lastPercent;
 static readonly Brush Green=new SolidColorBrush(Color.FromRgb(68,214,44)), Red=new SolidColorBrush(Color.FromRgb(255,116,93)), Amber=new SolidColorBrush(Color.FromRgb(240,193,85)), Gray=new SolidColorBrush(Color.FromRgb(178,184,177)), Blue=new SolidColorBrush(Color.FromRgb(129,217,251));
 [StructLayout(LayoutKind.Sequential)] struct Pos{public int X,Y;}
 [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Pos point,uint flags);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window,out RectNative rect);
 [StructLayout(LayoutKind.Sequential)] struct RectNative{public int Left,Top,Right,Bottom;}
 public BatteryOverlay(OverlayPreferences prefs,Action hideAction,Action openAction){
  preferences=prefs;hide=hideAction;open=openAction;InitializeComponent();
  var menu=new ContextMenu(); var panel=new MenuItem{Header=Loc.T("Kontrol panelini aç")};panel.Click+=(_,_)=>open();menu.Items.Add(panel);
  var reset=new MenuItem{Header=Loc.T("Konumu sıfırla")};reset.Click+=(_,_)=>{PositionDefault();SavePosition();};menu.Items.Add(reset);
  var close=new MenuItem{Header=Loc.T("Gizle")};close.Click+=(_,_)=>hide();menu.Items.Add(close);ContextMenu=menu;
  PositionDefault();
  if(prefs.X is double x&&prefs.Y is double y&&double.IsFinite(x)&&double.IsFinite(y)){Left=x;Top=y;}
  Loaded+=(_,_)=>{EnsureVisible();UpdateBar(lastPercent);};
  SizeChanged+=(_,_)=>UpdateBar(lastPercent);
 }
 void PositionDefault(){var area=SystemParameters.WorkArea;Left=area.Right-Width-20;Top=area.Top+20;}
 public void EnsureVisible(){
  var hwnd=new WindowInteropHelper(this).Handle;
  if(hwnd==IntPtr.Zero)return;
  if(!GetWindowRect(hwnd,out var r)||MonitorFromPoint(new Pos{X=(r.Left+r.Right)/2,Y=(r.Top+r.Bottom)/2},0)==IntPtr.Zero){PositionDefault();SavePosition();}
 }
 void SavePosition(){preferences.X=Left;preferences.Y=Top;preferences.Save();}
 void DragWidget(object sender,MouseButtonEventArgs e){
  if(e.ChangedButton!=MouseButton.Left||e.ButtonState!=MouseButtonState.Pressed)return;
  if(e.ClickCount==2){open();e.Handled=true;return;}
  try{DragMove();EnsureVisible();SavePosition();}catch(InvalidOperationException){}e.Handled=true;
 }
 void HideClick(object sender,RoutedEventArgs e)=>hide();
 public void UpdateReading(int? percent,bool estimated,bool? charging,bool? linked,DateTime? stamp,string? details){
  lastPercent=percent;
  Percent.Text=percent.HasValue?(estimated?"≈":"")+percent.Value+"%":"—";
  Brush color=percent==null?Gray:charging==true?Blue:percent<=15?Red:percent<=30?Amber:Green;
  Percent.Foreground=Bar.Background=color;
  Charging.Text=charging==true?"⚡":"";
  Status.Text=percent.HasValue?(charging==true?"Şarj • ":"Pil • ")+(stamp?.ToString("HH:mm:ss")??"—"): linked==false?"Bağlı değil":"Pil verisi yok";
  ToolTip="Barracuda X 2022 • "+Percent.Text+"\n"+Loc.T(Status.Text)+"\n"+Loc.T(details??"Kulaklıktan pil verisi bekleniyor")+"\n"+Loc.T("Sürükle: taşı • Çift tık: panel • Sağ tık: seçenekler");
  UpdateBar(percent);
 }
 void UpdateBar(int? p){
  var parent=Bar.Parent as Grid;double max=parent?.ActualWidth??0;
  double target=Math.Max(0,max*Math.Clamp(p??0,0,100)/100.0);
  double old=Bar.ActualWidth;Bar.BeginAnimation(FrameworkElement.WidthProperty,null);Bar.Width=target;
  if(SystemParameters.ClientAreaAnimation&&Math.Abs(old-target)>1)Bar.BeginAnimation(FrameworkElement.WidthProperty,new DoubleAnimation(old,target,TimeSpan.FromMilliseconds(350)){FillBehavior=FillBehavior.Stop});
 }
}
