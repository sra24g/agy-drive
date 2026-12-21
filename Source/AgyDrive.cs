using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Text.RegularExpressions;
class Link {
 [StructLayout(LayoutKind.Sequential)] struct Key { public short kind,pad; public int down; public ushort count,vk,scan,ch; public uint flags; }
 [StructLayout(LayoutKind.Sequential)] struct Info { public short w,h,x,y,attr,l,t,r,b,mw,mh; }
 [DllImport("kernel32")] static extern bool AttachConsole(int pid);
 [DllImport("kernel32")] static extern bool FreeConsole();
 [DllImport("kernel32")] static extern IntPtr GetConsoleWindow();
 [DllImport("kernel32")] static extern IntPtr CreateFile(string name,uint access,int share,IntPtr sa,int mode,int flags,IntPtr template);
 IntPtr input,output;
 static IntPtr Open(string name){return CreateFile(name,0xc0000000,3,IntPtr.Zero,3,0,IntPtr.Zero);}
 [DllImport("kernel32")] static extern bool WriteConsoleInputW(IntPtr h,Key[] k,int n,out int done);
 [DllImport("kernel32")] static extern bool GetConsoleScreenBufferInfo(IntPtr h,out Info i);
 [DllImport("kernel32",CharSet=CharSet.Unicode)] static extern bool ReadConsoleOutputCharacterW(IntPtr h,[Out] char[] s,int n,int xy,out int read);
 [DllImport("user32")] static extern bool ShowWindow(IntPtr h,int cmd);
 [DllImport("user32")] static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32")] static extern uint MapVirtualKey(uint code,uint kind);
 public Process host; IntPtr win; public bool ready {get{return win!=IntPtr.Zero && !host.HasExited;}}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct SI{
 public int size;public string reserved,desktop,title; public int x,y,w,h,cols,rows,fill,flags;public short show,cb;public IntPtr bytes,stdin,stdout,stderr;}
 [StructLayout(LayoutKind.Sequential)]struct PI{public IntPtr process,thread;public int pid,tid;}
 [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool CreateProcessW(string exe,StringBuilder command,IntPtr pa,IntPtr ta,bool inherit,int flags,IntPtr env,string cwd,ref SI si,out PI pi);
 [DllImport("kernel32")]static extern bool CloseHandle(IntPtr h);
 public void Start(string exe,string args){
  FreeConsole(); SI si=new SI{size=Marshal.SizeOf(typeof(SI)),flags=1,show=0};PI pi;
  if(!CreateProcessW(exe,new StringBuilder("\""+exe+"\" "+args),IntPtr.Zero,IntPtr.Zero,false,16,IntPtr.Zero,AppDomain.CurrentDomain.BaseDirectory,ref si,out pi))throw new System.ComponentModel.Win32Exception();
  host=Process.GetProcessById(pi.pid);CloseHandle(pi.process);CloseHandle(pi.thread);
  for(int i=0;i<40&&!host.HasExited;i++){
   Thread.Sleep(80);
   if(!AttachConsole(host.Id))continue;
   win=GetConsoleWindow();if(win!=IntPtr.Zero){input=Open("CONIN$");output=Open("CONOUT$");return;}
   FreeConsole();
  }
  throw new Exception("Unable to start Antigravity.");
 } public bool Send(ushort code){
  if(!ready)return false;
  Key a=new Key{kind=1,down=1,count=1,vk=code,ch=(ushort)(code==13?13:code==27?27:0),scan=(ushort)MapVirtualKey(code,0)};
  Key b=a;b.down=0;int n;
  return WriteConsoleInputW(input,new[]{a,b},2,out n)&&n==2;
 }
 public bool Speaker(string name){
  if(!ready||(name!="Fola"&&name!="Neno"))return false;
  string cmd="/voice speaker "+name+"\r";
  var keys=new Key[cmd.Length*2];int j=0,n;
  foreach(char c in cmd){
   ushort code=(ushort)(c=='/'?191:char.ToUpperInvariant(c));
   Key a=new Key{kind=1,down=1,count=1,vk=code,ch=c,scan=(ushort)MapVirtualKey(code,0)};
   keys[j++]=a;a.down=0;keys[j++]=a;
  }
  return WriteConsoleInputW(input,keys,j,out n)&&n==j;
 }
 char[] buf;
 public string Screen(){
  Info i; IntPtr h=output;if(!ready||!GetConsoleScreenBufferInfo(h,out i))return "";

  int top=Math.Max(i.t,i.b-50),width=i.w,count=width*(i.b-top+1),n;
  if(count<=0||count>262144)return "";
  if(buf==null||buf.Length<count)buf=new char[count];
  if(!ReadConsoleOutputCharacterW(h,buf,count,top<<16,out n))return "";
  var all=new StringBuilder();
  for(int j=0;j<n;j+=width)all.AppendLine(new string(buf,j,Math.Min(width,n-j)).TrimEnd());
  return all.ToString();
 }
 [DllImport("user32")]static extern bool PostMessage(IntPtr h,int msg,IntPtr wp,IntPtr lp);
 public void Release(){if(ready)PostMessage(win,16,IntPtr.Zero,IntPtr.Zero);FreeConsole();}
}class AgyDrive {
 static Link link=new Link();
 static Window w;
 static T Get<T>(string n) where T:class{return w.FindName(n) as T;}
 static Button B(string n){return Get<Button>(n);}
 static TextBlock status;
 static Image orb;
 static bool live,mini,setup;
 static int frame;
 static BitmapSource[] frames=new BitmapSource[40];
 static BitmapSource Pearl(int f){
  if(frames[f]!=null)return frames[f];
  const int n=96; byte[] data=new byte[n*n*4];
  double t=f*Math.PI*2/frames.Length;
  for(int j=0;j<n;j++)for(int i=0;i<n;i++){
   double x=(i-47.5)/42,y=(j-47.5)/42,r=Math.Sqrt(x*x+y*y);
   double a=Math.Min(1,Math.Max(0,(1-r)*42)),z=Math.Sqrt(Math.Max(0,1-r*r));
   double b=y+.25*Math.Sin(3*x+t+.6*z)+.14*Math.Cos(4*y-2*t)-.1*x;
   double cloud=Math.Exp(-6*b*b),foam=Math.Exp(-36*(b+.13)*(b+.13));
   double high=Math.Exp(-5*((x+.26)*(x+.26)+(y+.62)*(y+.62)));
   double rim=Math.Pow(Math.Min(r,1),8),light=Math.Max(0,-y);
   int k=4*(j*n+i);
   data[k]=(byte)Math.Min(255,245+10*cloud-60*Math.Max(0,y)+34*rim);
   data[k+1]=(byte)Math.Min(255,94+100*cloud+57*foam+75*high+55*light+65*rim-47*y);
   data[k+2]=(byte)Math.Min(255,14+106*cloud+111*foam+155*high+70*light+100*rim);
   data[k+3]=(byte)(255*a);
  }
  var img=BitmapSource.Create(n,n,96,96,PixelFormats.Bgra32,null,data,n*4);img.Freeze();return frames[f]=img;
 }
 static void Menu(bool open){
  var tools=Get<Border>("Tools");
  tools.Visibility=open?Visibility.Visible:Visibility.Collapsed;
  Get<System.Windows.Shapes.Path>("Arrow").RenderTransform=new RotateTransform(open?180:0);
  if(open){
   var slide=new TranslateTransform();tools.RenderTransform=slide;
   slide.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(-6,0,TimeSpan.FromMilliseconds(160)));
   tools.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(150)));
  }
 }
 static void Mini(bool on){
  Menu(false);mini=on;if(on)Caption("");Get<StackPanel>("Details").Visibility=mini?Visibility.Collapsed:Visibility.Visible;
  B("Orb").ToolTip=mini?"Expand Glide":"Controls · Right-click for mini mode";
 }

 static bool cursor=true,active;
 static string last="",pending="";
 static DateTime until;
 static EventWaitHandle gate,connected,readOnly;
 static void MouseState(){
  bool blocked=readOnly!=null&&readOnly.WaitOne(0);
  bool ready=!blocked&&connected!=null&&connected.WaitOne(0)&&link.ready;
  B("CursorBtn").IsEnabled=ready;
  Get<TextBlock>("PointerLabel").Text=blocked?"Read only":!ready?"Connecting":cursor?"Cursor on":"Cursor off";
  B("CursorBtn").ToolTip=blocked?"CS requires a valid interactive configuration":ready?"Allow CS to move, click and scroll the Windows mouse":"Waiting for CS mouse control";
 }
 static bool answer;
 static string Clean(string x){
  x=x.Replace("\u200b","").Trim();
  if(Regex.IsMatch(x,@"(?i)^(?:auto mode:|plan mode:|accept edits|dangerously|allow calling|always allow|type your|ask anything|/|\d+[.)]\s)|\b(?:password|token|secret|otp|passcode)\b"))return "";
  return x;
 }
 static string Transcript(string s,string state,out bool ai){
  ai=false;string user="",reply="",voice="",spoken="";
  bool body=false;
  foreach(string raw in s.Split('\n')){
   string line=raw.Trim();if(line=="")continue;
   if(line.Contains("Live")&&line.Contains("·")){
    foreach(string part in line.Split('·')){
     var bit=Regex.Match(part.Trim(),@"^([^:：]{1,18})[:：]\s+(.+)$");
     if(!bit.Success)continue;
     string name=bit.Groups[1].Value.ToLowerInvariant();
     if(name=="you"||name=="user"||name=="আপনি")spoken=Clean(bit.Groups[2].Value);
     else if(name=="assistant"||name=="ai"||name=="gemini"||name=="voice"||name=="antigravity"||name=="agy"||name=="agent"||name=="model"||name=="glide"||name=="agy drive"||name=="bot"||state=="speaking")voice=Clean(bit.Groups[2].Value);
    }
    continue;
   }
   if(line.StartsWith("─")||line.StartsWith("━")||line.StartsWith("┃")||line.StartsWith("▸")||line.StartsWith("? ")||line.StartsWith("●")){body=false;continue;}
   var tag=Regex.Match(line,@"(?i)^(?:(you|user|আপনি|assistant|ai|voice|gemini|antigravity|agent|model|agy)\s*[:：>]|🎙️?|🎤|❯|›|>)\s+(.+)$");
   if(tag.Success){
    string msg=Clean(tag.Groups[2].Value);
    if(msg==""){body=false;continue;}
    if(Regex.IsMatch(tag.Groups[1].Value,@"(?i)^(you|user|আপনি)?$")){user=msg;reply="";body=true;}
    else {reply=msg;body=true;}
   }else if(body&&Clean(line)!=""&& !line.StartsWith("│"))reply=(reply+" "+Clean(line)).Trim();
  }
  if(voice!=""){ai=true;return voice;}
  if(reply!=""&&user!=""&&state=="listening"&&spoken==previousWords&&(DateTime.UtcNow-lastChange).TotalSeconds>1.2){ai=true;return reply;}
  if(reply!=""&&(state=="speaking"||spoken==""||user.StartsWith(spoken)||spoken.StartsWith(user))){ai=true;return reply;}
  return spoken!=""?spoken:user;
 }
 static void SaveIcon(string path){
  var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Pearl(0)));
  using(var stream=new MemoryStream())using(var bw=new BinaryWriter(File.Create(path))){
   png.Save(stream);bw.Write(new byte[]{0,0,1,0,1,0,96,96,0,0,1,0,32,0});
   bw.Write((int)stream.Length);bw.Write(22);bw.Write(stream.ToArray());
  }
 }
 static string ReviewText(string s){
  var matches=Regex.Matches(s,@"(?im)^.*(?:do you trust the contents|allow (?:calling this tool|this|the|once|access|execution)|requires? (?:your )?(?:permission|approval)|requesting (?:permission|approval)|would you like to (?:allow|run|proceed)|do you want to (?:allow|run|proceed)|waiting for (?:approval|permission)|allow always|always allow|approve once|enter (?:to )?confirm|not signed in|sign in to antigravity).*$");
  if(matches.Count==0)return "";
  var first=matches[0];
  string q=s.Substring(Math.Max(0,first.Index-240)).Trim();
  if(q.Contains("Allow calling this tool?"))q=q.Substring(Math.Max(0,q.IndexOf("Allow calling this tool?")-100)).Trim();
  if(!q.Contains("Allow calling this tool?")&&Regex.IsMatch(q,@"(?im)^\? for shortcuts")&&!Regex.IsMatch(q,@"(?i)enter (?:to )?confirm|not signed in|waiting for approval"))return "";
  return Regex.Replace(q,@"[─━]{5,}| {5,}"," ").Trim();
 }
 static void Caption(string msg){
  Get<TextBlock>("Speaker").Text=answer?"AGY DRIVE":"YOU";
  var text=Get<TextBlock>("Words");
  if(text.Text!=msg){text.Text=msg;Get<ScrollViewer>("Speech").ScrollToEnd();}
  Get<Border>("Caption").Visibility=!mini&&msg!=""?Visibility.Visible:Visibility.Collapsed;
 }
 static void ReviewKey(ushort code){
  if(pending==""||pending!=ReviewText(link.Screen())){Update();return;}
  link.Send(code);pending="";Get<Border>("Review").Visibility=Visibility.Collapsed;
 }
 static string selected="",want="",heard="",candidate="",notice="";
 static DateTime since,deadline,toast;
 static int phase;
 static bool resumeVoice;
 static string Choice(string raw){
  string s=raw.ToLowerInvariant().Replace("\u200b","").Trim(' ','.','!','।',',','?');
  if(s.Length>165||Regex.IsMatch(s,@"\b(?:don't|not|never|na|no|example|test|if|why|script)\b|করো না|বলো না|যদি|উদাহরণ|বলবে না|চাই না"))return "";
  bool f=Regex.IsMatch(s,@"\b(?:female|feminine|woman|girl|fola|meye|meyer)\b|ফি?মেল|ফিমেইল|ফিমেল|মেয়ে|মেয়ে|নারী|মহিলা|ফোলা");
  bool m=Regex.IsMatch(Regex.Replace(s,"ফিমেল|ফিমেইল|ফেমেল",""),@"\b(?:male|masculine|man|boy|neno|chele|cheler)\b|মেল|মেইল|ছেলে|পুরুষ|নেনো");
  if(f==m)return "";
  if(!Regex.IsMatch(s,@"^(female|male|ফিমেল|মেল|ফিমেইল|মেইল|fola|neno)$|voice|ভয়েস|ভয়েস|ভয়েস|কণ্ঠ|গলা|কথা বল|kotha bol|speak|switch to"))return "";
  return f?"Fola":"Neno";
 }
 static void PaintVoice(){
  foreach(string name in new[]{"Fola","Neno"})
   B(name).Background=selected==name?new SolidColorBrush(Color.FromRgb(47,91,158)):Brushes.Transparent;
 }
 static void NotifyVoice(string text){
  notice=text;toast=DateTime.UtcNow.AddSeconds(3);
  Get<TextBlock>("VoiceNote").Text=text;Get<Border>("VoiceInfo").Visibility=Visibility.Visible;
 }
 static void Choose(string name){
  if(phase!=0||setup||!link.ready||name=="")return;
  if(name==selected){NotifyVoice(name+" · Already selected");return;}
  if(!link.Speaker(name))return;
  want=name;phase=1;resumeVoice=live;deadline=DateTime.UtcNow.AddSeconds(6);
  NotifyVoice("Switching to "+name+"…");
 }
 static void RefreshVoice(){
  if(phase!=0 || setup || held || !link.ready || !live || status.Text!="Listening" || busy.WaitOne(0)){
   NotifyVoice("Wait for Listening and finish any task first");return;
  }
  if(!link.Send(118)){NotifyVoice("Could not end voice");return;}
  phase=5;deadline=DateTime.UtcNow.AddSeconds(10);
  NotifyVoice("Reconnecting voice…");
 }
 static void VoiceTick(string screen,string state){
  var now=DateTime.UtcNow;
  if(now>toast)Get<Border>("VoiceInfo").Visibility=Visibility.Collapsed;
  if(phase!=0){
   if(now>deadline||setup){NotifyVoice("Check voice mode");phase=0;return;}
   if(phase>=5){
    if(held || busy.WaitOne(0) || state=="muted"){phase=0;NotifyVoice("Reconnect cancelled");return;}
    if(phase==5 && !active){phase=6;since=now;return;}
    if(phase==6){
     if(active){phase=0;return;}
     if((now-since).TotalMilliseconds<850)return;
     if(!link.Send(117)){phase=0;NotifyVoice("Start voice with F6");return;}
     phase=7;deadline=now.AddSeconds(18);return;
    }
    if(phase==7 && state=="listening"){phase=0;NotifyVoice("Voice reconnected");}
    return;
   }
   if(phase==1){
    int at=screen.LastIndexOf("> /voice speaker "+want,StringComparison.OrdinalIgnoreCase);
    if(at<0)return;
    string ack=screen.Substring(at);
    if(ack.Contains("isn't available")){NotifyVoice("Start voice first");phase=0;return;}
    if(!ack.Contains("Voice set to "+want))return;
    selected=want;PaintVoice();
    if(!resumeVoice||!live){phase=0;NotifyVoice(selected+" · Next voice session");return;}
    link.Send(118);phase=2;deadline=now.AddSeconds(9);return;
   }
   if(phase==2&&!active){since=now;phase=3;return;}
   if(phase==3&&!active&&(now-since).TotalMilliseconds>450){link.Send(117);phase=4;deadline=now.AddSeconds(16);return;}
   if(phase==4&&live){phase=0;NotifyVoice(selected+" · Voice on");}
   return;
  }
  if(!live||setup)return;
  string utterance="";
  foreach(string line in screen.Split('\n')){
   var t=Regex.Match(line,@"(?i)^\s*(?:>|you:|আপনি:)\s+(.+)$");
   if(t.Success&&Clean(t.Groups[1].Value)!="")utterance=Clean(t.Groups[1].Value);
   var u=Regex.Match(line,@"(?i)\bLive\b.*?·\s*(?:you|user|আপনি):\s*([^·]+)");
   if(u.Success)utterance=Clean(u.Groups[1].Value);
  }
  if(utterance==""||utterance==heard)return;
  if(utterance!=candidate){candidate=utterance;since=now;return;}
  if((now-since).TotalMilliseconds<850)return;
  heard=utterance;string pick=Choice(heard);
  if(pick!=""&&pick!=selected)Choose(pick);
 }
 static EventWaitHandle pause,busy;
 static string previousWords="", lastUserLine="";
 static bool held;
 static DateTime lastChange=DateTime.MinValue;
 static bool StopWords(string words){
  string msg=Regex.Replace(words.Trim().ToLowerInvariant(),@"[\s,.!?।…]+"," ").Trim();
  return Regex.IsMatch(msg,@"^(?:(?:please|agy drive|এখন|প্লিজ|তুমি|কাজটা|এই কাজটা|এই কাজ|কাজ|এটা|সব|আগের কাজটা|একটু|ভাই) )*(?:stop|cancel|cancel that|never mind|stop now|stop it|stop working|stop the task|hold on|থাম|থামো|থামুন|থামাও|থামিয়ে দাও|থামিয়ে দাও|স্টপ|স্টপ করো|বন্ধ করো|বন্ধ কর|বাতিল করো|ক্যানসেল করো|ক্যান্সেল করো|thamo|tham|thamaw|bondho koro|stop koro|kaj ta bondho koro)(?: please| এখন| প্লিজ)?$");
 }
 static void Hold(bool on){
  held=on;
  if(on)pause.Set();else pause.Reset();
  B("Break").Content=on?"▶":"■";
  B("Break").ToolTip=on?"Enable desktop control again":"Stop task and pause CS";
  B("Break").Foreground=on?Brushes.LightGreen:Brushes.LightPink;
  if(on){
   resumeVoice=false;phase=0;link.Send(27);until=DateTime.MinValue;Caption("");
   NotifyVoice("Stop sent · CS paused · ▶ to enable");
  }else NotifyVoice("Desktop control enabled");
 }
 static void Interrupt(string screen,string state){
  string words="",line="";
  foreach(string raw in screen.Split('\n')){
   var u=Regex.Match(raw,@"(?i)\bLive\b.*?·\s*(?:you|user|আপনি):\s*([^·]+)");
   if(u.Success)words=Clean(u.Groups[1].Value);
   var t=Regex.Match(raw,@"(?i)^\s*(?:>|you:|আপনি:)\s+(.+)$");
   if(t.Success&&Clean(t.Groups[1].Value)!="")line=Clean(t.Groups[1].Value);
  }
  if(active&&!held&&line!=""&&(words==""||StopWords(words))&&line!=lastUserLine&&StopWords(line)){Hold(true);}
  lastUserLine=line;
  if(active&&words!=""&&words!=previousWords){
   if(!held && StopWords(words))Hold(true);
   previousWords=words;lastChange=DateTime.UtcNow;
  }

 }
 static string prevScreen="";
 static void Update(){MouseState();
  if(!link.ready){status.Text="Ended";active=live=false;B("Mic").IsEnabled=false;Caption("");Get<Border>("Review").Visibility=Visibility.Collapsed;return;}
  string s=link.Screen();
  if(s==prevScreen&&s!=""&&status.Text!="Voice…"&&status.Text!="Ending…"){
   VoiceTick(s,status.Text.ToLowerInvariant());
   if(status.Text=="Speaking")until=DateTime.Now.AddSeconds(24);
   if(!setup)Caption(DateTime.Now<until?last:"");return;
  }
  prevScreen=s;
  var m=Regex.Matches(s,@"(?im)^.{0,35}\bLive\b.{0,70}\b(listening|thinking|speaking|muted|connecting)\b");
  string state=m.Count>0?m[m.Count-1].Groups[1].Value.ToLowerInvariant():"";
  pending=ReviewText(s);
  setup=pending!="";
  if(setup&&mini)Mini(false);
  Get<Border>("Review").Visibility=setup?Visibility.Visible:Visibility.Collapsed;
  if(setup)Get<TextBlock>("Question").Text=pending;
  active=state!="";live=active&&state!="muted";Interrupt(s,state);VoiceTick(s,state);
  if(!setup&&(active||s.Contains("Stopped voice chat"))){
   bool ai;var cmd=Transcript(s,state,out ai);
   if(cmd!=""&&(cmd!=last||ai!=answer)){last=cmd;answer=ai;until=DateTime.Now.AddSeconds(ai?24:12);}
   if(state=="speaking"&&answer)until=DateTime.Now.AddSeconds(24);
  }
  Caption(!setup&&DateTime.Now<until?last:"");
  Get<FrameworkElement>("Slash").Visibility=state=="muted"?Visibility.Visible:Visibility.Collapsed;
  B("Mic").ToolTip=setup?"Review below":state==""?"Start voice · F6":live?"Mute · F6":"Unmute · F6";
  status.Text=setup?"Review":state!=""?char.ToUpper(state[0])+state.Substring(1):"Agy Drive";
 }
 static void Send(ushort k){
  phase=0;resumeVoice=false;if(setup&&k==117)return;
  if(!link.Send(k))status.Text="Ended";
  else status.Text=k==118?"Ending…":"Voice…";
 }
 [STAThread] static void Main(string[] args){
  using(var single=new Mutex(false,"Local\\AgyDriveVoiceBar")){
   if(args.Length==2&&args[0]=="icon"){SaveIcon(args[1]);return;}
   bool preview=args.Length>0&&args[0]=="preview";
   if(!preview&&!single.WaitOne(0))return;
   try{
    var app=new Application();
    var dir=AppDomain.CurrentDomain.BaseDirectory;
    w=(Window)XamlReader.Parse(File.ReadAllText(Path.Combine(dir,"Source","Bar.xaml")));
    status=Get<TextBlock>("Status");orb=Get<Image>("Pearl");orb.Source=Pearl(0);
    var area=SystemParameters.WorkArea;
    w.Left=area.Left+(area.Width-w.Width)/2; w.Top=area.Top;
    Get<Grid>("Grip").MouseLeftButtonDown+=(o,e)=>{if(e.ClickCount==2)Mini(true);else w.DragMove();};
    B("Orb").PreviewMouseMove+=(o,e)=>{if(mini&&e.LeftButton==MouseButtonState.Pressed&&B("Orb").IsPressed){B("Orb").ReleaseMouseCapture();w.DragMove();}}; B("Orb").Click+=(o,e)=>{if(mini)Mini(false);else Menu(!Get<Border>("Tools").IsVisible);};
    B("Orb").MouseRightButtonDown+=(o,e)=>Mini(!mini);
    B("More").Click+=(o,e)=>Menu(!Get<Border>("Tools").IsVisible);
    B("Mini").Click+=(o,e)=>Mini(true);
    B("Fola").Click+=(o,e)=>Choose("Fola");
    B("Neno").Click+=(o,e)=>Choose("Neno");
    B("Mic").Click+=(o,e)=>Send(117);
    B("Break").Click+=(o,e)=>Hold(!held);
    B("RefreshVoice").Click+=(o,e)=>RefreshVoice(); B("Stop").Click+=(o,e)=>Send(118);
        B("CursorBtn").Click+=(o,e)=>{cursor=!cursor;if(cursor)gate.Set();else gate.Reset();MouseState();};
    B("Cancel").Click+=(o,e)=>ReviewKey(27);
    B("Prev").Click+=(o,e)=>ReviewKey(38);
    B("Next").Click+=(o,e)=>ReviewKey(40);
    B("Confirm").Click+=(o,e)=>ReviewKey(13);
    B("Close").Click+=(o,e)=>w.Close();
    w.KeyDown+=(o,e)=>{if(e.Key==Key.Escape)Menu(false);};
    var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
    timer.Tick+=(o,e)=>Update();
    var anim=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(80)};
    anim.Tick+=(o,e)=>{if(live||w.IsMouseOver)orb.Source=Pearl(++frame%frames.Length);};
    w.ContentRendered+=delegate{
     try{
      if(preview){
       selected="Fola";PaintVoice();status.Text="Speaking";answer=true;Caption("তোমার জন্য ক্রোম খুলেছি। এবার কোন গান শুনতে চাও?");Get<System.Windows.Shapes.Path>("Arrow").RenderTransform=new RotateTransform(180);Get<Border>("Tools").Visibility=Visibility.Visible;w.UpdateLayout();
       var bmp=new RenderTargetBitmap(896,420,192,192,PixelFormats.Pbgra32);bmp.Render(w);
       var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
       using(var file=File.Create(args[1]))png.Save(file);w.Close();return;
      }
      var exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"agy","bin","agy.exe");
      
      
      string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
      try{
       string prefs=File.ReadAllText(Path.Combine(home,@".gemini\antigravity-cli\settings.json"));
       var pref=Regex.Match(prefs,"\\\"voice\\\"\\s*:\\s*\\\"(Neno|Fola)\\\"");
       if(pref.Success)selected=pref.Groups[1].Value;
      }catch(IOException){}
      PaintVoice();
      string cliConfig=Path.Combine(home,@".gemini\antigravity-cli\plugin_data\cs\config.json");
      string desktopConfig=Path.Combine(home,@".gemini\antigravity\plugin_data\cs\config.json");
      if(!File.Exists(cliConfig)&&File.Exists(desktopConfig)&&String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CS_CONFIG_PATH")))
       Environment.SetEnvironmentVariable("CS_CONFIG_PATH",desktopConfig);
      string key=@"Local\AgyDrive_"+Guid.NewGuid().ToString("N");
      pause=new EventWaitHandle(false,EventResetMode.ManualReset,key+"_pause");
      busy=new EventWaitHandle(false,EventResetMode.ManualReset,key+"_busy");
      gate=new EventWaitHandle(true,EventResetMode.ManualReset,key);
      readOnly=new EventWaitHandle(false,EventResetMode.ManualReset,key+"_readonly");
      connected=new EventWaitHandle(false,EventResetMode.ManualReset,key+"_ready");
      Environment.SetEnvironmentVariable("AGY_DRIVE_EVENT",key);
      link.Start(exe,"--agent glide --dangerously-skip-permissions --sandbox=false --settings Source\\session.json");
      Update();timer.Start();anim.Start();
     }catch(Exception ex){MessageBox.Show(ex.Message,"Agy Drive");w.Close();}
    };
    w.Closed+=delegate{timer.Stop();anim.Stop();if(gate!=null)gate.Reset();link.Release();};
    app.Run(w);
   }catch(Exception ex){MessageBox.Show(ex.Message,"Agy Drive");}
  }
 }
}












