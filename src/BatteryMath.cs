using System;
using System.Linq;
namespace BarracudaStudio;
internal static class BatteryMath {
 // Model-specific voltage thresholds observed/documented by leag/razer-barracuda (1532:0552),
 // not a universal Li-ion curve. Do NOT use charging voltage as a state-of-charge reading.
 static readonly int[] Thresholds={3301,3380,3466,3549,3715,3798,3881,3964,4047,4130};
 public static int? Estimate(int? mv,bool? cable){
  if(cable!=false||mv is null||mv<Thresholds.First()||mv>Thresholds.Last())return null;
  for(int i=1;i<Thresholds.Length;i++)if(mv<=Thresholds[i])return (int)Math.Round((i-1)*10+10d*(mv.Value-Thresholds[i-1])/(Thresholds[i]-Thresholds[i-1]));
  return null;
 }
 public static string Test(){
  var list=new[]{(Estimate(3301,false)==0,"minimum"),(Estimate(3798,false)==50,"model 50% threshold"),(Estimate(3831,false)==54,"interpolation"),(Estimate(4130,false)==90,"last measured threshold"),(Estimate(4200,false)==null,"no fabricated 100"),(Estimate(4180,true)==null,"charging voltage excluded"),(Estimate(3804,null)==null,"unknown cable excluded")};
  if(list.Any(t=>!t.Item1))throw new InvalidOperationException("Battery interpolation failed");
  return "Battery model: "+list.Length+"/"+list.Length+" checks passed"+Environment.NewLine+string.Join(Environment.NewLine,list.Select(t=>"PASS "+t.Item2));
 }
}
