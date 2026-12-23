using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using BarracudaBattery;
namespace BarracudaControl;
public sealed record DeviceState(string Status, bool Dongle, bool? Linked, int? Battery, bool? Cable, int? Millivolts, int? Preset, int[]? Eq, bool? Dnd, int? Standby);
public sealed class Headset {
    static readonly object Gate=new();
    static byte seq=0x60;
    HidDevice dev;
    readonly List<byte> stream=new();
    Headset(HidDevice dev){this.dev=dev;}
    static List<HidInfo> Interfaces()=>Hid.Enumerate(0x1532,new ushort[]{0x0552}).Where(x=>x.UsagePage==0xff00&&x.InputLength==64&&x.OutputLength==64&&(x.OutputReportId==0||x.OutputReportId==1)).ToList();
    static DeviceState Empty(string s,bool d=false,bool? l=null)=>new(s,d,l,null,null,null,null,null,null,null);
    byte[]? Request(byte family,byte[] payload,Func<byte[],byte,byte[]?> match){
        byte sn=seq;seq=(byte)(seq>=0x7f?0x60:seq+1);
        int start=family==0x06?9:8;var buffer=new byte[64];buffer[0]=1;buffer[1]=0x80;buffer[2]=(byte)(start+payload.Length-3);buffer[3]=0x50;buffer[4]=0x41;buffer[5]=family;buffer[6]=sn;buffer[7]=(byte)payload.Length;Array.Copy(payload,0,buffer,start,payload.Length);
        if(!dev.Write(buffer,1000))return null;
        var clock=Stopwatch.StartNew();while(clock.ElapsedMilliseconds<2000){
            var report=dev.Read(Math.Max(1,2000-(int)clock.ElapsedMilliseconds));if(report==null)return null;
            if(report.Length<3||report[0]!=1||report[1]!=0x80)continue;
            int count=report[2];if(count>61||count>report.Length-3){stream.Clear();continue;}stream.AddRange(report.Skip(3).Take(count));
            while(stream.Count>=10){
                if(stream[0]!=0x50||stream[1]!=0x49){stream.Clear();break;}
                int size=10+stream[8]+(stream[9]<<8);if(size>256){stream.Clear();break;}if(stream.Count<size)break;
                var frame=stream.Take(size).ToArray();stream.RemoveRange(0,size);var output=match(frame,sn);if(output!=null)return output;
            }
        }
        return null;
    }
    static bool Ack(byte[] p,byte family,byte sn)=>p.Length>=13&&p[2]==1&&p[10]==family&&p[11]==(sn|0x80)&&p[12]==0;
    int? LinkGet(byte cmd){bool ack=false;var x=Request(0x0e,new[]{cmd},(p,s)=>{if(Ack(p,0x0e,s))ack=true;return ack&&p.Length==12&&p[2]==0x0e&&p[10]==cmd?new[]{p[11]}:null;});return x==null?null:x[0];}
    bool Route(byte b){var x=Request(0x0e,new byte[]{0xe1,b},(p,s)=>Ack(p,0x0e,s)?Array.Empty<byte>():null);return x!=null&&LinkGet(0xe0)==b;}
    byte[]? Customer(byte param,byte[]? data=null){
        data??=Array.Empty<byte>(); var body=new[]{param,(byte)0,(byte)data.Length}.Concat(data).ToArray();
        return Request(0x08,body,(p,s)=>p.Length>=13&&p[2]==8&&p[10]==param&&p[11]==1&&p.Length==13+p[12]?p.Skip(13).ToArray():null);
    }
    int? Get(byte param,Func<int,bool> valid){var x=Customer(param);return x?.Length==1&&valid(x[0])?x[0]:null;}
    int? Voltage(){var r=Request(6,new byte[]{0x31},(p,s)=>Ack(p,6,s)&&p.Length>=15?p.Skip(13).Take(2).ToArray():null);if(r==null)return null;int v=r[0]|r[1]<<8;return v>=2500&&v<=4500?v:null;}
    bool PrepareSettings(){var x=Request(6,new byte[]{0x25,0x34,0x12,0x5a,0x5a,1,0,0,0,0xf0,0,0,0},(p,s)=>Ack(p,6,s)&&p.Length==17&&p[13]==0xf0&&p[14]==0&&p[15]==0&&p[16]==0?Array.Empty<byte>():null);return x!=null;}
    static bool PresetValue(int v)=>v==0||v==7||v==8||v==9||v==255;
    static bool StandbyValue(int v)=>new[]{0,5,15,30,45,60}.Contains(v);
    bool Restore()=>Route(0)||Route(0);
    DeviceState ReadInternal(bool settings){
        dev.Flush();int? link=LinkGet(0xe3);
        if(link!=1)return Empty(link==0?"Kulaklık bağlı değil":"Bağlantı doğrulanamadı",true,link==0?false:null);
        int? transport=LinkGet(0xe6),route=LinkGet(0xe0);
        if(transport==null||(transport.Value&8)==0||route!=0)return Empty("Güvenli veri yolu doğrulanamadı",true,true);
        DeviceState state=Empty("Veri okunamadı",true,true);
        bool restored=false;try{
          if(!Route(1)){state=Empty("Veri yolu açılmadı",true,true);}
          else {
            var battery=Get(0x21,v=>v<=100);var cable=Get(0x2a,v=>v<=1);var voltage=Voltage();
            int? preset=null,dnd=null,standby=null;int[]? eq=null;
            if(settings&&PrepareSettings()){
                preset=Get(0x13,PresetValue);var bands=Customer(0x15);if(bands?.Length==10&&bands.All(v=>v<=10))eq=bands.Select(v=>(int)v-5).ToArray();
                dnd=Get(0x27,v=>v<=1);standby=Get(0x2c,StandbyValue);
            }
            state=new(battery!=null||voltage!=null?"Bağlı":"Bağlı · pil yanıtı yok",true,true,battery,cable==null?null:cable==1,voltage,preset,eq,dnd==null?null:dnd==1,standby);
          }
        }finally{restored=Restore();}
        if(!restored)return Empty("Veri yolu geri yüklenemedi · dongle'ı yeniden tak",true,true);
        return state;
    }
    public static DeviceState Read(bool settings=true){lock(Gate){try{
        var list=Interfaces();if(list.Count==0)return Empty("USB dongle bulunamadı");
        if(list.Count!=1)return Empty("Birden fazla kontrol arayüzü · işlem yapılmadı",true);
        using var dev=new HidDevice(list[0]);return new Headset(dev).ReadInternal(settings);
    }catch(Exception e){return Empty("HID hatası: "+e.Message,true);}}}
    public static string Write(byte get,byte[] value){lock(Gate){try{
        bool valid=get switch{0x13=>value.Length==1&&PresetValue(value[0]),0x15=>value.Length==10&&value.All(v=>v<=10),0x27=>value.Length==1&&value[0]<=1,0x2c=>value.Length==1&&StandbyValue(value[0]),_=>false};
        if(!valid)return "Geçersiz ayar";
        var list=Interfaces();if(list.Count!=1)return "Dongle doğrulanamadı";
        using var dev=new HidDevice(list[0]);var h=new Headset(dev);dev.Flush();
        if(h.LinkGet(0xe3)!=1)return "Kulaklık bağlantısı doğrulanmadı";
        var trans=h.LinkGet(0xe6);if(trans==null||(trans.Value&8)==0||h.LinkGet(0xe0)!=0)return "Veri yolu güvenli değil";
        string result="Ayar doğrulanamadı; tekrar denenmedi.";bool restored;
        try{
            if(h.Route(1)&&h.PrepareSettings()){
                var previous=h.Customer(get);if(previous==null||previous.Length!=value.Length)result="Mevcut ayar okunamadı; değişiklik yapılmadı.";
                else {
                  var set=h.Customer((byte)(get|0x80),value);
                  if(set?.Length==1&&set[0]==0){var actual=h.Customer(get);if(actual!=null&&actual.SequenceEqual(value))result="Ayar kaydedildi ve kulaklıktan doğrulandı.";}
                  else result="Kulaklık değişikliği onaylamadı; tekrar denenmedi.";
                }
            }
        }finally{restored=h.Restore();}
        return restored?result:"Veri yolu geri yüklenemedi. Dongle'ı yeniden tak.";
    }catch(Exception e){return "HID hatası: "+e.Message;}}}
}

