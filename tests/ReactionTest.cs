using System;
using System.Collections.Generic;
partial class Yaya{
 public static void CheckReactions(){
  pets=new[]{new Yaya(false),new Yaya(true),new Yaya(true,true)};
  var all=new HashSet<string>();
  foreach(var p in pets){
   for(int k=0;k<2;k++){
    string last=null;
    for(int cycle=0;cycle<100;cycle++){
     var seen=new HashSet<string>();
     for(int i=0;i<25;i++){string line=p.EventLine(k);if(line==last||!seen.Add(line)||line.Length==0)throw new Exception(line);all.Add(line);last=line;}
    }
   }
  }
  if(all.Count!=150)throw new Exception("count "+all.Count);
  var a=pets[0];a.Show();a.Impact(22,false);if(a.pending!=0)throw new Exception("impact");
  a.announceAt=0;SpeakContact();if(a.pending!=-1||bubble==null||!bubble.Visible)throw new Exception("bubble");
  a.Impact(18,false);if(a.pending!=-1)throw new Exception("bounce");
  bubble.Hide();a.ledge=new IntPtr(1);a.Contact(true);a.announceAt=0;SpeakContact();if(!bubble.Visible||a.pending!=-1)throw new Exception("seat");
  quiet=true;a.Contact(true);if(a.pending!=-1)throw new Exception("quiet");
  Console.WriteLine("150 unique, 15000 draws, impact, bubble, debounce, seat, quiet PASS");
 }
}
class ReactionTest{[STAThread]static void Main(){Yaya.CheckReactions();}}
