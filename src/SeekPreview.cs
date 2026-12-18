using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using P=System.IntPtr;
class Preview:Form {
 [DllImport("kernel32",CharSet=CharSet.Unicode)] static extern bool SetDllDirectory(string dir);
 [DllImport("user32")] static extern bool SetProcessDPIAware();
 [DllImport("user32")] static extern P GetForegroundWindow();
 [DllImport("user32")] static extern uint GetWindowThreadProcessId(P h,out int pid);
 [DllImport("user32")] static extern bool GetClientRect(P h,out Rect r);
 [DllImport("user32")] static extern bool ClientToScreen(P h,ref Point p);
 struct Rect {public int x,y,w,h;}
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate P Lock(P data,P planes);
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Display(P data,P pic);
 const string dll="libvlc.dll";
 [DllImport(dll)] static extern P libvlc_new(int n,P args);
 [DllImport(dll)] static extern P libvlc_media_new_location(P v,string url);
 [DllImport(dll)] static extern void libvlc_media_add_option(P m,string opt);
 [DllImport(dll)] static extern P libvlc_media_player_new_from_media(P m);
 [DllImport(dll)] static extern void libvlc_media_release(P m);
 [DllImport(dll)] static extern void libvlc_video_set_callbacks(P p,Lock l,P u,Display d,P data);
 [DllImport(dll)] static extern void libvlc_video_set_format(P p,string fmt,int w,int h,int pitch);
 [DllImport(dll)] static extern int libvlc_media_player_play(P p);
 [DllImport(dll)] static extern void libvlc_media_player_set_pause(P p,int pause);
 [DllImport(dll)] static extern long libvlc_media_player_get_length(P p);
 [DllImport(dll)] static extern void libvlc_media_player_set_time(P p,long t);
 [DllImport(dll)] static extern void libvlc_media_player_stop(P p);
 [DllImport(dll)] static extern void libvlc_media_player_release(P p);
 [DllImport(dll)] static extern int libvlc_video_get_size(P p,int n,out int w,out int h);
 static P vlc,player,mem=Marshal.AllocHGlobal(320*192*4);
 static Lock grab=delegate(P data,P planes){fresh=true;Marshal.WriteIntPtr(planes,mem);return P.Zero;};
 static AutoResetEvent ready=new AutoResetEvent(false);
 static byte[] pixels=new byte[320*180*4];
 static volatile bool fresh; static Display display=delegate {if(!fresh)return;fresh=false;lock(pixels) Marshal.Copy(mem,pixels,0,pixels.Length);ready.Set();};
 static long length;
 static double ratio;
 static void CloseVideo(){
  if(player!=P.Zero){libvlc_media_player_stop(player);libvlc_media_player_release(player);player=P.Zero;}
  length=0;
 }
 static bool OpenVideo(string uri,bool interactive=false){
  CloseVideo();
  if(!uri.StartsWith("file:///"))return false;
  if(vlc==P.Zero)vlc=libvlc_new(0,P.Zero);
  if(vlc==P.Zero)return false;
  P media=libvlc_media_new_location(vlc,uri);
  if(media==P.Zero)return false;
  foreach(string opt in new[]{"no-audio","no-spu","no-video-title-show","avcodec-hw=none","no-input-fast-seek"})libvlc_media_add_option(media,":"+opt);
  player=libvlc_media_player_new_from_media(media);libvlc_media_release(media);
  if(player==P.Zero)return false;
  libvlc_video_set_callbacks(player,grab,P.Zero,display,P.Zero);
  libvlc_video_set_format(player,"RV32",320,180,1280);
  ready.Reset();
  if(libvlc_media_player_play(player)!=0||!WaitForFrame(interactive?uri:null,5000))return false;
  libvlc_media_player_set_pause(player,1);
  Thread.Sleep(80);
  int w,h;libvlc_video_get_size(player,0,out w,out h);
  ratio=w>0&&h>0?(double)w/h:16.0/9;
  for(int i=0;i<15&&length<=0;i++){length=libvlc_media_player_get_length(player);if(length<=0)Thread.Sleep(50);}
  return length>0;
 }
 static bool WaitForFrame(string uri,int timeout){
  for(int elapsed=0;elapsed<timeout;elapsed+=50){
   if(uri!=null && (source!=uri || target<0))return false;
   if(ready.WaitOne(50))return true;
  }
  return false;
 }
 static Bitmap Seek(long t,string uri=null){
  libvlc_media_player_set_time(player,t);libvlc_media_player_set_pause(player,0);Thread.Sleep(35);ready.Reset();
  bool ok=WaitForFrame(uri,1600);libvlc_media_player_set_pause(player,1);if(!ok)return null;
  Bitmap b=new Bitmap(320,180,PixelFormat.Format32bppRgb);
  var bits=b.LockBits(new Rectangle(0,0,320,180),ImageLockMode.WriteOnly,b.PixelFormat);
  lock(pixels) Marshal.Copy(pixels,0,bits.Scan0,pixels.Length);
  b.UnlockBits(bits);return b;
 }
 static string dir=AppDomain.CurrentDomain.BaseDirectory;
 static volatile string source="";
 static volatile int target=-1;
 Bitmap frame;string stamp;
 volatile int visit;
 long leaveAt;
 readonly Stopwatch clock=Stopwatch.StartNew();
 void LeaveBar(){
  if(target>=0){target=-1;visit++;leaveAt=0;}
  if(Visible)Hide();
 }
 void Hover(int x){
  leaveAt=0;
  if(!current.StartsWith("file:///"))return;
  target=Math.Max(0,Math.Min(10000,x));
  if(Visible)Place();
 }
 void Decode(){
  string last="";int pos=-1,shown=-1,failures=0;
  long retry=0, idleSince=-1;
  while(true){
   Thread.Sleep(20);
   string s=source;
   if(s!=last){last=s;pos=-1;failures=0;retry=0;CloseVideo();}
   int id=visit,x=target;
   if(x<0||!s.StartsWith("file:///")){
    if(idleSince<0)idleSince=clock.ElapsedMilliseconds;
    if(player!=P.Zero && clock.ElapsedMilliseconds-idleSince>=3000)CloseVideo();
    Thread.Sleep(40);
    continue;
   }
   idleSince=-1;
   if(length<=0){
    if(clock.ElapsedMilliseconds<retry)continue;
    if(!OpenVideo(s,true)){CloseVideo();if(target>=0 && source==s && id==visit)retry=clock.ElapsedMilliseconds+1500;continue;}
    failures=0;pos=-1;continue;
   }
   if(x==pos&&shown==id)continue;
   long t=Math.Min(Math.Max(0,length-400),length*x/10000);
   Bitmap b=Seek(t,s);
   if(b==null){
    if(target<0 || source!=s)continue;
    if(++failures>=2){CloseVideo();retry=clock.ElapsedMilliseconds+200;}
    continue;
   }
   failures=0;pos=x;shown=id;double aspect=ratio;
   string label=TimeSpan.FromMilliseconds(t).ToString(length>=3600000?@"hh\:mm\:ss":@"mm\:ss");
   BeginInvoke((Action)delegate{
    if(target<0||visit!=id||source!=s||current!=s){b.Dispose();return;}
    if(frame!=null)frame.Dispose();frame=b;
    stamp=label;
    ClientSize=new Size(244,(int)Math.Min(260,240/aspect)+26);
    Place();Invalidate();if(!Visible)Show();
   });
  }
 }
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x080000A0;return c;}}
 protected override void OnPaint(PaintEventArgs e){
  if(frame==null)return;
  e.Graphics.DrawImage(frame,new Rectangle(2,2,240,Height-26));
  TextRenderer.DrawText(e.Graphics,stamp,Font,new Rectangle(0,Height-24,Width,24),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 }
 int bar;
 void Place(){
  var pt=Cursor.Position;var a=Screen.FromPoint(pt).WorkingArea;
  Location=new Point(Math.Max(a.Left,Math.Min(a.Right-Width,pt.X-Width/2)),Math.Max(a.Top,bar-Height-40));
 }
 [DllImport("user32")] static extern short GetAsyncKeyState(int key);
 bool held;
 int count;string current="";
 void Tick(){
  if(count++%10==0){
   var instances=Process.GetProcessesByName("vlc");if(instances.Length==0)Environment.Exit(0);foreach(var instance in instances)instance.Dispose();
   try{
    string s=File.ReadAllText(dir+"current.txt").Trim();
    if(s=="quit")Environment.Exit(0);
    if(s!=""&&s!=current){LeaveBar();current=s;source=s;}
   }catch(IOException){}
  }
  P win=GetForegroundWindow();int pid;GetWindowThreadProcessId(win,out pid);
  Rect r;Point origin=new Point(),pt=Cursor.Position;
  bool active=false;
  try{using(var proc=Process.GetProcessById(pid))active=proc.ProcessName=="vlc";}catch(ArgumentException){}
  if(active&&GetClientRect(win,out r)&&ClientToScreen(win,ref origin)&&r.w>200){
   bool key=GetAsyncKeyState(0x77)<0 && (Control.ModifierKeys & (Keys.Control|Keys.Shift))==(Keys.Control|Keys.Shift);
   if(key&&!held && pt.X>=origin.X && pt.X<origin.X+r.w/3 && pt.Y>origin.Y && pt.Y<origin.Y+r.h){
    margin=pt.X-origin.X;offset=origin.Y+r.h-pt.Y;
    File.WriteAllLines(dir+"layout.txt",new[]{offset.ToString(),margin.ToString()});
    System.Media.SystemSounds.Asterisk.Play();
   }
   held=key;
   if(r.w<=margin*2){LeaveBar();return;}
   int left=origin.X+margin;
   bar=origin.Y+r.h-offset;
   int pad=target>=0?5:0;
   if(Math.Abs(pt.Y-bar)<=zone+pad && pt.X>=left-8-pad && pt.X<=origin.X+r.w-margin+8+pad){
    Hover((pt.X-left)*10000/(r.w-2*margin));return;
   }
   if(target>=0){
    if(leaveAt==0)leaveAt=clock.ElapsedMilliseconds+130;
    if(clock.ElapsedMilliseconds<leaveAt)return;
   }
  }
  LeaveBar();
 }
 System.Windows.Forms.Timer timer;
 int offset=56,margin=54,zone=17;
 Preview(){
  FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;BackColor=Color.FromArgb(26,26,28);
  using(Graphics g=CreateGraphics()){double k=g.DpiX/96;offset=(int)(offset*k);margin=(int)(margin*k);zone=(int)(zone*k);}
  if(File.Exists(dir+"layout.txt")){
   string[] cfg=File.ReadAllLines(dir+"layout.txt");
   if(cfg.Length>=2){offset=int.Parse(cfg[0]);margin=int.Parse(cfg[1]);}
  }
  timer=new System.Windows.Forms.Timer();timer.Interval=25;timer.Tick+=delegate{Tick();};timer.Start();
  new Thread(Decode){IsBackground=true}.Start();
 }
 [STAThread] static void Main(string[] args){
  if(args.Length==1 && (args[0]=="--install-startup" || args[0]=="--remove-startup")){
   if(Process.GetProcessesByName("vlc").Length!=0)Environment.Exit(2);
   Environment.Exit(Startup.Apply(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"vlc"),args[0]=="--install-startup"));
  }
  SetProcessDPIAware();
  bool first;using(var mutex=new Mutex(true,"Local\\VLCSeekPreview",out first)){
   if(!first)return;
   SetDllDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"VideoLAN\VLC"));

   if(args.Length>0){
    if(!OpenVideo(new Uri(Path.GetFullPath(args[0])).AbsoluteUri))Environment.Exit(2);
    foreach(int t in new[]{1000,5000,2000})using(var b=Seek(t)){if(b==null)Environment.Exit(3);Console.WriteLine("{0} {1} {2}",length,t,b.GetPixel(0,0));}
    OpenVideo("-");return;
   }
   var app=new Preview();Application.Run();
   GC.KeepAlive(app);
  }
 }
}
