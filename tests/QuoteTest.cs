using System;
using System.Collections.Generic;
partial class Yaya {
 [STAThread]static void MainTest(){}
 public static void CheckLines(){
 var total=new HashSet<string>();
 foreach(var p in new[]{new Yaya(false),new Yaya(true),new Yaya(true,true)}){
 for(int k=0;k<5;k++){
 int n=k==0?20:5;string last=null;
 for(int j=0;j<100;j++){
 var seen=new HashSet<string>();
 for(int i=0;i<n;i++){string s=p.Quote(k);if(s==last||!seen.Add(s)||s.Length==0)throw new Exception();last=s;total.Add(s);}
 }
 }}
 Console.WriteLine(total.Count);if(total.Count!=120)throw new Exception();
 }}
class TestLines{[STAThread]static void Main(){Yaya.CheckLines();}}
