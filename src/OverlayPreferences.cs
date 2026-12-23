using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace BarracudaStudio;
public sealed class OverlayPreferences {
    public bool Visible { get; set; }
    public double? X { get; set; }
    public double? Y { get; set; }
    static readonly string FilePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BarracudaControl","overlay.json");
    public static OverlayPreferences Load(){try{return JsonSerializer.Deserialize<OverlayPreferences>(File.ReadAllText(FilePath))??new();}catch{return new();}}
    public void Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);string temp=FilePath+".tmp";File.WriteAllText(temp,JsonSerializer.Serialize(this));File.Move(temp,FilePath,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
}
