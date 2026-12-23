using System;
using System.IO;
using Microsoft.Win32;
namespace BarracudaStudio;
internal static class StartupPreference {
 const string Key=@"Software\Microsoft\Windows\CurrentVersion\Run",Name="BarracudaControl";
 static string Command=>"\""+Environment.ProcessPath+"\" --minimized";
 public static bool Enabled{get{try{using var k=Registry.CurrentUser.OpenSubKey(Key);return string.Equals(k?.GetValue(Name) as string,Command,StringComparison.OrdinalIgnoreCase);}catch{return false;}}}
 public static void Set(bool enable){
   using var k=Registry.CurrentUser.CreateSubKey(Key,true)??throw new InvalidOperationException("Cannot open startup settings");
   if(enable)k.SetValue(Name,Command,RegistryValueKind.String);
   else if(string.Equals(k.GetValue(Name) as string,Command,StringComparison.OrdinalIgnoreCase))k.DeleteValue(Name,false);
 }
}
