using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.IO;
using System.Diagnostics;

namespace BarracudaStudio {
internal record AudioEndpoint(string Id,string Name);
internal record SurroundState(AudioEndpoint? Physical,AudioEndpoint? Virtual,string DefaultName,bool VirtualSelected,bool StereoSelected,string? AppPath,bool SoftwareInstalled,string Error);
internal static class Surround {
 const string RenderKey=@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Render";
 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class EnumeratorClass {}
 [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")] interface IEnum {
  [PreserveSig] int EnumAudioEndpoints(int flow,uint mask,out ICollection collection);
  [PreserveSig] int GetDefaultAudioEndpoint(int flow,int role,out IDevice device);
  [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)]string id,out IDevice device);
  [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr callback);
  [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr callback);
 }
 [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")] interface ICollection {
  [PreserveSig] int GetCount(out uint count);
  [PreserveSig] int Item(uint n,out IDevice device);
 }
 [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("D666063F-1587-4E43-81F1-B948E807363F")] interface IDevice {
  [PreserveSig] int Activate(ref Guid iid,uint clsctx,IntPtr activationParams,out IntPtr result);
  [PreserveSig] int OpenPropertyStore(uint mode,out IntPtr propertyStore);
  [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);
  [PreserveSig] int GetState(out uint state);
 }
 [ComImport,Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")] class PolicyClass {}
 // Windows' undocumented endpoint-policy interface; invoked only from an explicit routing button,
 // never for Communications. Readback verifies both roles; on failure restore previous endpoints.
 [ComImport,Guid("f8679f50-850a-41cf-9c72-430f290290c8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IPolicy {
  [PreserveSig] int GetMixFormat(string n,IntPtr a);
  [PreserveSig] int GetDeviceFormat(string n,bool b,IntPtr a);
  [PreserveSig] int ResetDeviceFormat(string n);
  [PreserveSig] int SetDeviceFormat(string n,IntPtr a,IntPtr b);
  [PreserveSig] int GetProcessingPeriod(string n,bool b,IntPtr a,IntPtr d);
  [PreserveSig] int SetProcessingPeriod(string n,IntPtr a);
  [PreserveSig] int GetShareMode(string n,IntPtr a);
  [PreserveSig] int SetShareMode(string n,IntPtr a);
  [PreserveSig] int GetPropertyValue(string n,bool b,IntPtr a,IntPtr c);
  [PreserveSig] int SetPropertyValue(string n,bool b,IntPtr a,IntPtr c);
  [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id,int role);
  [PreserveSig] int SetEndpointVisibility(string n,bool b);
 }
 static void Check(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 static void Release(object? o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
 static string NameFromId(string id){
  try{int offset=id.LastIndexOf('{');string guid=offset>=0?id.Substring(offset):"";using var key=Registry.LocalMachine.OpenSubKey(RenderKey+"\\"+guid+"\\Properties");if(key==null)return "Windows ses çıkışı";
   string display=key.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},14")?.ToString()??"";string iface=key.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6")?.ToString()??"";
   return string.IsNullOrWhiteSpace(iface)?(string.IsNullOrWhiteSpace(display)?"Windows ses çıkışı":display):string.IsNullOrWhiteSpace(display)||display==iface?iface:display+" ("+iface+")";
  }catch{return "Windows ses çıkışı";}
 }
 static string? DefaultId(IEnum mm,int role){IDevice? d=null;try{if(mm.GetDefaultAudioEndpoint(0,role,out d)<0||d==null)return null;Check(d.GetId(out string id));return id;}finally{Release(d);}}
 static List<AudioEndpoint> Enumerate(IEnum mm){ICollection? collection=null;var found=new List<AudioEndpoint>();try{Check(mm.EnumAudioEndpoints(0,1,out collection));Check(collection.GetCount(out uint n));for(uint i=0;i<n;i++){IDevice? d=null;try{Check(collection.Item(i,out d));Check(d.GetId(out var id));found.Add(new AudioEndpoint(id,NameFromId(id)));}finally{Release(d);}}return found;}finally{Release(collection);}}
 static bool IsVirtual(AudioEndpoint e)=>e.Name.Contains("7.1 Surround Sound",StringComparison.OrdinalIgnoreCase)||e.Name.Contains("Razer 7.1",StringComparison.OrdinalIgnoreCase);
 static bool IsPhysical(AudioEndpoint e)=>e.Name.Contains("Barracuda X",StringComparison.OrdinalIgnoreCase)&&!IsVirtual(e);
 static (string? app,bool installed) GetApp(){
   // Only inspect known Razer installation locations, not the user's broader files.
   bool installed=false;string? path=null;foreach(var d in new[]{Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)}){var direct=Path.Combine(d,"Programs","Razer","7.1 Surround Sound.lnk");if(File.Exists(direct))return(direct,true);}
   foreach(var hive in new[]{Registry.LocalMachine,Registry.CurrentUser})foreach(string sub in new[]{@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"}){
    try{using var root=hive.OpenSubKey(sub);if(root==null)continue;foreach(string keyName in root.GetSubKeyNames()){using var k=root.OpenSubKey(keyName);string n=k?.GetValue("DisplayName")?.ToString()??"";if(!n.Contains("7.1 Surround Sound",StringComparison.OrdinalIgnoreCase))continue;installed=true;string location=k?.GetValue("InstallLocation")?.ToString()??"";string icon=k?.GetValue("DisplayIcon")?.ToString()??"";var candidate=icon.Split(',')[0].Trim().Trim('"');if(File.Exists(candidate)&&candidate.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)&&!Path.GetFileName(candidate).Contains("unins",StringComparison.OrdinalIgnoreCase))path=candidate;
     if(path==null&&Directory.Exists(location)){foreach(var exe in Directory.EnumerateFiles(location,"*.exe",SearchOption.TopDirectoryOnly)){if(Path.GetFileName(exe).Contains("Surround",StringComparison.OrdinalIgnoreCase)&&!Path.GetFileName(exe).Contains("unins",StringComparison.OrdinalIgnoreCase)){path=exe;break;}}}
    }}catch{}
   }
   foreach(var baseDir in new[]{Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)}){
     try{if(!Directory.Exists(baseDir))continue;foreach(var link in Directory.EnumerateFiles(baseDir,"*.lnk",SearchOption.AllDirectories)){string n=Path.GetFileNameWithoutExtension(link);if(n.Contains("7.1 Surround Sound",StringComparison.OrdinalIgnoreCase)&&!n.Contains("uninstall",StringComparison.OrdinalIgnoreCase)){installed=true;path=link;break;}}}catch{}
   }
   return(path,installed);
 }
 public static SurroundState Inspect(){IEnum? mm=null;try{mm=(IEnum)(object)new EnumeratorClass();var all=Enumerate(mm);var physical=all.Where(IsPhysical).ToArray();var virt=all.Where(IsVirtual).ToArray();var p=physical.Length==1?physical[0]:null;var v=virt.Length==1?virt[0]:null;var multimedia=DefaultId(mm,1);var console=DefaultId(mm,0);var current=all.FirstOrDefault(x=>x.Id==multimedia);var app=GetApp();return new(p,v,current?.Name??"Bilinmiyor",v!=null&&multimedia==v.Id&&console==v.Id,p!=null&&multimedia==p.Id&&console==p.Id,app.app,app.installed,"");}catch(Exception e){return new(null,null,"Bilinmiyor",false,false,null,false,e.Message);}finally{Release(mm);}}
 public static string Route(bool surround){IEnum? mm=null;IPolicy? policy=null;string? old0=null,old1=null;try{mm=(IEnum)(object)new EnumeratorClass();var all=Enumerate(mm);var matches=all.Where(surround?IsVirtual:IsPhysical).ToArray();if(matches.Length!=1)return "Tek bir doğrulanmış çıkış bulunamadı; işlem yapılmadı.";string target=matches[0].Id;old0=DefaultId(mm,0);old1=DefaultId(mm,1);if(old0==null||old1==null)return "Mevcut Windows çıkışı okunamadı; işlem yapılmadı.";
  if(old0==target&&old1==target)return "Seçili çıkış doğrulandı.";policy=(IPolicy)(object)new PolicyClass();Check(policy.SetDefaultEndpoint(target,0));Check(policy.SetDefaultEndpoint(target,1));if(DefaultId(mm,0)!=target||DefaultId(mm,1)!=target)throw new InvalidOperationException("Windows çıkış değişikliği doğrulanamadı.");return surround?"7.1 Windows çıkışı seçildi. İşleme durumu Razer uygulamasına bağlı.":"Stereo Windows çıkışı doğrulandı.";
 }catch(Exception e){if(policy!=null&&old0!=null&&old1!=null){try{policy.SetDefaultEndpoint(old0,0);policy.SetDefaultEndpoint(old1,1);}catch{}}return "Çıkış değiştirilemedi: "+e.Message;}finally{Release(policy);Release(mm);}}
 [ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IAudioMeter {
  [PreserveSig] int GetPeakValue(out float level);
  [PreserveSig] int GetMeteringChannelCount(out uint channels);
  [PreserveSig] int GetChannelsPeakValues(uint channels,IntPtr values);
  [PreserveSig] int QueryHardwareSupport(out uint mask);
 }
 internal sealed class OutputMeter:IDisposable {
  IAudioMeter? meter; string? endpoint; DateTime check=DateTime.MinValue;
  public string? EndpointName{get;private set;}
  public float? Sample(){
   try{
    if(meter==null||DateTime.UtcNow>=check){
     check=DateTime.UtcNow.AddSeconds(3);IEnum? mm=null;IDevice? d=null;
     try{mm=(IEnum)(object)new EnumeratorClass();Check(mm.GetDefaultAudioEndpoint(0,1,out d));Check(d.GetId(out string id));if(meter==null||id!=endpoint){Release(meter);meter=null;endpoint=null;EndpointName=null;var iid=typeof(IAudioMeter).GUID;Check(d.Activate(ref iid,23,IntPtr.Zero,out IntPtr ptr));try{meter=(IAudioMeter)Marshal.GetObjectForIUnknown(ptr);}finally{Marshal.Release(ptr);}endpoint=id;EndpointName=NameFromId(id);}}finally{Release(d);Release(mm);}
    }
    if(meter==null)return null;
    Check(meter.GetPeakValue(out float peak));return float.IsFinite(peak)?Math.Clamp(peak,0f,1f):null;
   }catch{Release(meter);meter=null;endpoint=null;EndpointName=null;return null;}
  }
  public void Dispose(){Release(meter);meter=null;endpoint=null;EndpointName=null;}
 }
 public static void Open(string path)=>Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
}
}

