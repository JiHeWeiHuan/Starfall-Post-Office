using System;
using System.Windows.Forms;
class Dummy:Form{
 [STAThread]static void Main(){var f=new Dummy();f.TopMost=true;f.StartPosition=FormStartPosition.Manual;f.SetBounds(400,400,500,400);var t=new Timer{Interval=60};int n=0;t.Tick+=delegate{if(n==0){f.TopMost=false;f.TopMost=true;f.BringToFront();}if(System.IO.File.Exists("move.flag")){f.Left=500;if(++n>12)f.Close();}};t.Start();Application.Run(f);}
}
