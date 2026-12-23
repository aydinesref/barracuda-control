using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Windows;
using BarracudaControl;

namespace BarracudaStudio;
public partial class App:Application {
 const string MutexName="BarracudaControlApp", ShowName="BarracudaControlApp.Show.v2", CloseName="BarracudaControlApp.Close.v2";
 Mutex? mutex;bool owner,restart;EventWaitHandle? showEvent,closeEvent;RegisteredWaitHandle? showWait,closeWait;
 protected override void OnStartup(StartupEventArgs e){
  base.OnStartup(e);Loc.Load(e.Args);
  if(e.Args.Length==2&&e.Args[0]=="--self-test"){
   try{File.WriteAllText(e.Args[1],BatteryMath.Test());Shutdown(0);}catch(Exception ex){File.WriteAllText(e.Args[1],ex.ToString());Shutdown(1);}return;
  }
  if(e.Args.Length>=2&&e.Args[0]=="--render-preview"){
   try{var preview=new MainWindow(true);preview.RenderPreview(e.Args[1]);Shutdown(0);}catch(Exception ex){Directory.CreateDirectory(e.Args[1]);File.WriteAllText(Path.Combine(e.Args[1],"error.txt"),ex.ToString());Shutdown(1);}return;
  }
  if(e.Args.Contains("--shutdown")){Shutdown(SignalShutdown());return;}
  mutex=new Mutex(true,MutexName,out owner);
  if(!owner){
   try{using var signal=EventWaitHandle.OpenExisting(ShowName);signal.Set();}catch(WaitHandleCannotBeOpenedException){MessageBox.Show(Loc.English?"Barracuda Control is already running. Exit the previous version from the tray.":"Barracuda Control zaten çalışıyor. Eski sürümü sistem tepsisinden kapat.","Barracuda Control");}
   Shutdown(0);return;
  }
  if(e.Args.Length==2&&e.Args[0]=="--probe"){
   try{var state=Headset.Read(true);File.WriteAllText(e.Args[1],JsonSerializer.Serialize(state,new JsonSerializerOptions{WriteIndented=true}));Shutdown(state.Linked==true?0:1);}catch(Exception ex){File.WriteAllText(e.Args[1],ex.ToString());Shutdown(1);}return;
  }
  showEvent=new EventWaitHandle(false,EventResetMode.AutoReset,ShowName);
  closeEvent=new EventWaitHandle(false,EventResetMode.AutoReset,CloseName);
  var main=new MainWindow();MainWindow=main;
  showWait=ThreadPool.RegisterWaitForSingleObject(showEvent,(_,_)=>Dispatcher.BeginInvoke(new Action(main.ShowWindow)),null,Timeout.Infinite,false);
  closeWait=ThreadPool.RegisterWaitForSingleObject(closeEvent,(_,_)=>Dispatcher.BeginInvoke(new Action(main.RequestExit)),null,Timeout.Infinite,false);
  if(e.Args.Contains("--minimized"))main.Loaded+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>main.WindowState=WindowState.Minimized));
  main.Show();
 }
 static int SignalShutdown(){
  try{
   using var m=Mutex.OpenExisting(MutexName);using var signal=EventWaitHandle.OpenExisting(CloseName);signal.Set();
   try{if(!m.WaitOne(TimeSpan.FromSeconds(20)))return 2;m.ReleaseMutex();return 0;}
   catch(AbandonedMutexException){m.ReleaseMutex();return 0;}
  }catch(WaitHandleCannotBeOpenedException){try{using var m=Mutex.OpenExisting(MutexName);return 2;}catch(WaitHandleCannotBeOpenedException){return 0;}}
 }
 public void RequestRestart(){restart=true;(MainWindow as MainWindow)?.RequestExit();}
 protected override void OnExit(ExitEventArgs e){
  showWait?.Unregister(null);closeWait?.Unregister(null);showEvent?.Dispose();closeEvent?.Dispose();
  if(owner){try{mutex?.ReleaseMutex();}catch(ApplicationException){}}mutex?.Dispose();
  base.OnExit(e);
  if(restart&&Environment.ProcessPath is string exe)try{Process.Start(new ProcessStartInfo(exe){UseShellExecute=true});}catch{}
 }
}
