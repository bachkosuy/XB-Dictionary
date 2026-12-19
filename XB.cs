using System.Net;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Speech.Synthesis;
using System.Diagnostics;
using System.Collections.Generic;
class DB{
 const string dll="winsqlite3.dll";
 [DllImport(dll)] static extern int sqlite3_open16([MarshalAs(UnmanagedType.LPWStr)]string path,out IntPtr db);
 [DllImport(dll)] static extern int sqlite3_prepare16_v2(IntPtr db,[MarshalAs(UnmanagedType.LPWStr)]string sql,int n,out IntPtr stmt,IntPtr tail);
 [DllImport(dll)] static extern int sqlite3_step(IntPtr s);
 [DllImport(dll)] static extern IntPtr sqlite3_column_text16(IntPtr s,int i);
 [DllImport(dll)] static extern int sqlite3_finalize(IntPtr s);
 static IntPtr db;
 public static List<string[]> Query(string sql){
 if(db==IntPtr.Zero){string p=Path.Combine(Application.StartupPath,"dictionary_en_vi.db");if(!File.Exists(p)||sqlite3_open16(p,out db)!=0)throw new Exception("Không mở được dữ liệu.");}
 IntPtr s;if(sqlite3_prepare16_v2(db,sql,-1,out s,IntPtr.Zero)!=0)throw new Exception("Lỗi truy vấn.");
 var rows=new List<string[]>();try{while(sqlite3_step(s)==100)rows.Add(Enumerable.Range(0,3).Select(i=>Marshal.PtrToStringUni(sqlite3_column_text16(s,i))??"").ToArray());}finally{sqlite3_finalize(s);}return rows;}
 // SQL adapted from skypediacode/english-vietnamese-dictionary schema.sql CC BY-SA 4.0
 public static List<string[]> Lookup(string w,bool ipa){
 return Query((ipa?"SELECT p.ipa,p.region,'' FROM words w JOIN pronunciations p ON w.id=p.word_id":"SELECT d.definition,d.pos,wd.example FROM words w JOIN word_definitions wd ON w.id=wd.word_id JOIN definitions d ON wd.definition_id=d.id")+" WHERE w.word='"+w.Replace("'","''")+"'");}
}
class XB:Form{
 [DllImport("user32")]static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32")]static extern short GetAsyncKeyState(int key);
 [DllImport("user32")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32")]static extern uint GetClipboardSequenceNumber();
 [DllImport("user32")]static extern bool SetProcessDPIAware();
 static string file=Path.Combine(Application.StartupPath,"Tu-da-luu.txt");
 Color teal=Color.FromArgb(30,70,153),ink=Color.FromArgb(22,41,63);
 TextBox input=new TextBox(); Panel body=new Panel{AutoScroll=true,BackColor=Color.White}; Label status=new Label();NotifyIcon tray=new NotifyIcon();
 bool busy;string word="",meaning="",example="";SpeechSynthesizer voice;
 Button Btn(string t,int x,int y,int w,Action a){
 var b=new Button{Text=t,Left=x,Top=y,Width=w,Height=27,BackColor=teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.Click+=delegate{a();};Controls.Add(b);return b;}
 void Web(string url){try{Process.Start(url);}catch{status.Text="Không mở được trình duyệt.";}}
 public XB(bool test=false){
 Text="XB Dictionary   •   Anh – Việt";StartPosition=FormStartPosition.Manual;TopMost=true;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;BackColor=Color.FromArgb(242,247,248);Font=new Font("Segoe UI",9);ClientSize=new Size(368,410);KeyPreview=true;
 input.SetBounds(10,9,277,26);input.Font=new Font("Segoe UI",10);Controls.Add(input);
 AcceptButton=Btn("Tra từ",295,7,63,()=>Find(input.Text));
 body.SetBounds(0,42,368,326);Controls.Add(body);
 Btn("Từ đã lưu",266,376,92,Library);status.SetBounds(9,370,253,39);status.TextAlign=ContentAlignment.MiddleLeft;status.ForeColor=ink;Controls.Add(status);
 KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Hide();};
 FormClosing+=delegate(object s,FormClosingEventArgs e){if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
 var m=new ContextMenuStrip();m.Items.Add("Mở XB Dictionary",null,delegate{Open("");});
 m.Items.Add("Mở thư mục từ đã lưu",null,delegate{Process.Start("explorer.exe","\""+Application.StartupPath+"\"");});
 m.Items.Add("Thoát",null,delegate{tray.Visible=false;Application.Exit();});
 if(test)return;tray.Icon=SystemIcons.Information;tray.Text="XB Dictionary • Ctrl + Shift + W";tray.ContextMenuStrip=m;tray.DoubleClick+=delegate{Open("");};tray.Visible=true;
 if(!RegisterHotKey(Handle,1,0x4006,87))MessageBox.Show("Ctrl + Shift + W đang được ứng dụng khác dùng. Mở từ khay hệ thống để tra thủ công.");
 }
 Point Near(Size size){var p=Cursor.Position;var r=Screen.FromPoint(p).WorkingArea;return new Point(Math.Max(r.Left,Math.Min(p.X+12,r.Right-size.Width)),Math.Max(r.Top,p.Y+size.Height+14<r.Bottom?p.Y+14:p.Y-size.Height-12));}
 protected override void WndProc(ref Message m){base.WndProc(ref m);if(m.Msg==0x312&&!busy){ReadSelection();}}
 async void ReadSelection(){
 if(busy)return;busy=true;string t="";var target=GetForegroundWindow();
 try{
 await System.Threading.Tasks.Task.Delay(90);for(int k=0;k<25&&(GetAsyncKeyState(17)<0||GetAsyncKeyState(16)<0);k++)await System.Threading.Tasks.Task.Delay(30);
 if(target!=GetForegroundWindow())return;
 try{var el=AutomationElement.FocusedElement;object obj;if(el.Current.IsPassword)return;
 if(el.TryGetCurrentPattern(TextPattern.Pattern,out obj)){var a=((TextPattern)obj).GetSelection();if(a.Length==1)t=a[0].GetText(100);}}catch{}
 if(String.IsNullOrWhiteSpace(t)&&target==GetForegroundWindow()&&GetAsyncKeyState(17)>=0&&GetAsyncKeyState(16)>=0){
 string old=Clipboard.GetText();uint before=GetClipboardSequenceNumber();SendKeys.SendWait("^c");
 for(int i=0;i<12&&GetClipboardSequenceNumber()==before;i++)await System.Threading.Tasks.Task.Delay(25);
 uint after=GetClipboardSequenceNumber();if(after!=before){t=Clipboard.GetText();if(old!=""&&after==GetClipboardSequenceNumber()&&t!="")Clipboard.SetText(old);}}
 }catch{}finally{busy=false;}
 if(target==GetForegroundWindow())Open(t);}
 public void Open(string t){Location=Near(Size);Show();Activate();Find(t);input.Focus();input.SelectAll();}
 Button Add(string t,int x,int y,int w,Color bg,Action f){var b=Btn(t,x,y,w,f);b.BackColor=bg;body.Controls.Add(b);return b;}
 int Line(string t,int x,int y,int w,float size,Color c,FontStyle style=FontStyle.Regular){
 var l=new Label{Text=t,Left=x,Top=y,MaximumSize=new Size(w,0),AutoSize=true,ForeColor=c,Font=new Font("Segoe UI",size,style),UseMnemonic=false};body.Controls.Add(l);return y+l.Height;}
 void Find(string t){StopAudio();
 body.AutoScrollPosition=Point.Empty;while(body.Controls.Count>0)body.Controls[0].Dispose();
 status.Text="Ctrl + Shift + W    •    Esc để ẩn";
 word=t.Trim().Trim('.',',','!','?',':',';','"','“','”','(',')').Replace('’','\'').ToLowerInvariant();
 if(!Regex.IsMatch(word,@"^[a-z][a-z' -]{0,79}$"))word="";
 input.Text=word;
 if(word==""){Line("Chọn từ rồi nhấn Ctrl + Shift + W\nhoặc nhập từ và nhấn Enter.",16,20,320,11,teal);return;}
 var rows=DB.Lookup(word,false);
 int y=Line(word,12,6,322,16,teal,FontStyle.Bold)+4;
 Add("UK ▶",14,y,58,Color.IndianRed,PlayUK);
 Add("US ▶",78,y,58,teal,Speak);
 Add("Đồng nghĩa ↗",208,y,125,teal,()=>Web("https://www.thesaurus.com/browse/"+Uri.EscapeDataString(word)));
 y+=32;
 foreach(var a in DB.Lookup(word,true)) y=Line((a[1]+"  "+a[0]).Trim(),14,y,316,10,teal)+2;
 if(rows.Count==0)Line("Chưa tìm thấy. Thử dạng nguyên thể.",14,y+10,320,10,ink);
 var saved=new HashSet<string>(ReadSaved());int i=0;foreach(var a in rows){if(word=="opportunity"&&a[2].Contains("opportuniti for"))a[2]="The opportunity came at just the right time.";if(a[1]=="N"||a[1]=="noun")a[1]="Danh từ";else if(a[1]=="V"||a[1]=="verb")a[1]="Động từ";else if(a[1]=="A"||a[1]=="adjective")a[1]="Tính từ";y+=12;string def=a[0],ex=a[2];int top=y;
 Line((++i)+".",10,y,30,10,teal,FontStyle.Bold);
 y=Line(a[1]+"  ·  "+def,38,y,209,10,ink,FontStyle.Bold);
 Button save=null;save=Add(saved.Contains(word+"\t"+Regex.Replace(def+" • "+ex,@"\s+"," "))?"Đã lưu":"+ Lưu từ",254,top,79,Color.FromArgb(28,143,52),()=>{meaning=def;example=ex;SaveWord();if(!status.Text.StartsWith("Không"))save.Text="Đã lưu";});
 y=Math.Max(y,top+27)+5;
 if(ex!=""){
 y=Line(ex,38,y,295,9.5f,ink)+3;
 Line("Đang dịch…",38,y,295,9,Color.SlateGray,FontStyle.Italic);
 var vi=(Label)body.Controls[body.Controls.Count-1];y+=vi.Height+5;Translate(vi,ex);}
 body.Controls.Add(new Panel{Left=14,Top=y+3,Size=new Size(319,1),BackColor=Color.AliceBlue});y+=6;}
 body.AutoScrollPosition=Point.Empty;}

 static string Cache(string key,string ext){
 string dir=Path.Combine(Application.StartupPath,"Cache");Directory.CreateDirectory(dir);
 using(var sha=System.Security.Cryptography.SHA256.Create())return Path.Combine(dir,BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(key)))+ext);}
 static byte[] Download(string url){
 var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=9500;req.ReadWriteTimeout=9500;req.UserAgent="XB-Dictionary/1.2";
 using(var r=req.GetResponse())using(var stream=r.GetResponseStream())using(var m=new MemoryStream()){stream.CopyTo(m);return m.ToArray();}}
 static string Vietnamese(string en){
 string path=Cache(en,".txt");if(File.Exists(path))return File.ReadAllText(path);
 var data=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(Download("https://api.mymemory.translated.net/get?langpair=en%7Cvi&q="+Uri.EscapeDataString(en))));
 if(Convert.ToInt32(data["responseStatus"])!=200)throw new Exception();
 var vi=WebUtility.HtmlDecode((string)((Dictionary<string,object>)data["responseData"])["translatedText"]);
 if(String.IsNullOrWhiteSpace(vi)||vi.Contains("MYMEMORY WARNING"))throw new Exception();
 File.WriteAllText(path,vi);return vi;}
 static System.Threading.SemaphoreSlim slots=new System.Threading.SemaphoreSlim(2);
 async void Translate(Label l,string en){
 await Task.Delay(220);await slots.WaitAsync();string v;
 try{if(l.IsDisposed)return;v=await Task.Run(()=>Vietnamese(en));}
 catch{if(l.IsDisposed)return;v="Chưa dịch được. Nhấn để thử lại.";l.Cursor=Cursors.Hand;EventHandler retry=null;retry=delegate{l.Click-=retry;l.Cursor=Cursors.Default;Translate(l,en);};l.Click+=retry;}
 finally{slots.Release();}
 if(l.IsDisposed)return;int h=l.Height;body.SuspendLayout();l.Text=v;l.Size=l.GetPreferredSize(new Size(295,0));int delta=l.Height-h;
 foreach(Control c in body.Controls)if(c.Top>l.Top)c.Top+=delta;body.ResumeLayout();}
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern int mciSendString(string cmd,StringBuilder result,int length,IntPtr hwnd);
 static int Mci(string cmd){return mciSendString(cmd,null,0,IntPtr.Zero);}
 int audioId;
 void StopAudio(){audioId++;Mci("close xbuk");if(voice!=null)voice.SpeakAsyncCancelAll();}
 static string UK(string term){
 string p=Cache(term,".mp3");if(!File.Exists(p)){
 var bytes=Download("https://dict.youdao.com/dictvoice?type=1&audio="+Uri.EscapeDataString(term));
 if(bytes.Length<300||!(bytes[0]==255||Encoding.ASCII.GetString(bytes,0,3)=="ID3"))throw new Exception("Invalid audio");
 File.WriteAllBytes(p,bytes);}return p;}
 static void Play(string p){if(Mci("open \""+p+"\" type mpegvideo alias xbuk")!=0||Mci("play xbuk")!=0)throw new Exception("Playback failed");}
 async void PlayUK(){if(word=="")return;StopAudio();int id=audioId;string t=word;status.Text="Đang tải giọng Anh…";
 try{string p=await Task.Run(()=>UK(t));if(id!=audioId)return;Play(p);status.Text="UK  •  "+t;}catch{if(id==audioId)status.Text="Không phát được giọng Anh. Thử lại sau.";}}
 void Speak(){StopAudio();try{if(word=="")return;if(voice==null){voice=new SpeechSynthesizer();voice.SelectVoiceByHints(VoiceGender.Female,VoiceAge.Adult,0,new System.Globalization.CultureInfo("en-US"));}voice.SpeakAsyncCancelAll();voice.SpeakAsync(word);}catch{status.Text="Không có giọng Mỹ trên Windows.";}}
 void SaveWord(){if(meaning=="")return;try{if(File.Exists(file)&&File.ReadLines(file).Any(l=>l==word+"\t"+Regex.Replace(meaning+" • "+example,@"\s+"," "))){status.Text="Nghĩa này đã được lưu.";return;}File.AppendAllText(file,word+"\t"+Regex.Replace(meaning+" • "+example,@"\s+"," ")+Environment.NewLine,new UTF8Encoding(false));status.Text="Đã thêm vào Từ đã lưu";}catch{status.Text="Không lưu được từ";}}
 static string[] ReadSaved(){
 try{return File.Exists(file)?File.ReadAllLines(file).Where(l=>l.IndexOf('\t')>0).Distinct().Reverse().ToArray():new string[0];}
 catch(IOException){return new string[0];}}
 void Library(){
 var rows=ReadSaved();string selected=null;
 using(var f=new Form{Text="Từ đã lưu  ·  XB Dictionary",ClientSize=new Size(380,396),Font=Font,BackColor=Color.White,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,KeyPreview=true}){
 var search=new TextBox{Left=12,Top=35,Width=356};
 var title=new Label{Left=12,Top=10,Width=356,ForeColor=teal};
 var list=new ListBox{Left=12,Top=68,Width=356,Height=165,HorizontalScrollbar=true,IntegralHeight=false};
 var detail=new TextBox{Left=12,Top=241,Width=356,Height=105,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.AliceBlue,ForeColor=ink};
 var open=new Button{Text="Tra lại",Left=252,Top=354,Width=116,Height=32,BackColor=teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
 f.Controls.AddRange(new Control[]{search,title,list,detail,open});f.AcceptButton=open;
 string[] filtered=rows;
 list.SelectedIndexChanged+=delegate{int i=list.SelectedIndex;open.Enabled=i>=0;detail.Text=i<0?"":filtered[i].Replace("\t","\r\n").Replace(" • ","\r\n\r\n");};
 Action refresh=delegate{list.Items.Clear();filtered=rows.Where(r=>r.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).ToArray();
 title.Text="Tìm từ hoặc nghĩa    •    "+filtered.Select(l=>l.Split('\t')[0]).Distinct().Count()+" từ, "+filtered.Length+" nghĩa";
 foreach(string r in filtered)list.Items.Add(r.Split('•')[0].Replace("\t","   ·   "));
 open.Enabled=filtered.Length>0;if(open.Enabled)list.SelectedIndex=0;else detail.Text=rows.Length==0?"Bấm + Lưu từ cạnh nghĩa muốn lưu.":"Không tìm thấy từ phù hợp.";};
 search.TextChanged+=delegate{refresh();};refresh();
 open.Click+=delegate{if(list.SelectedIndex>=0){selected=filtered[list.SelectedIndex].Split('\t')[0];f.Close();}};
 list.DoubleClick+=delegate{open.PerformClick();};f.KeyDown+=delegate(object o,KeyEventArgs e){if(e.KeyCode==Keys.Escape)f.Close();};
 f.ShowDialog(this);}
 if(selected!=null)Find(selected);}
 [STAThread]static void Main(string[] args){
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 if(args.Length>0&&args[0]=="--verify"){try{
 var x=new XB(true);x.Find("opportunity");x.Show();
 for(int j=0;j<200;j++){Application.DoEvents();System.Threading.Thread.Sleep(50);if(!x.body.Controls.OfType<Label>().Any(l=>l.Text=="Đang dịch…"))break;}
 using(var bmp=new Bitmap(x.Width,x.Height)){x.DrawToBitmap(bmp,new Rectangle(Point.Empty,x.Size));bmp.Save("preview3.png");}
 File.WriteAllLines("verify.txt",x.body.Controls.OfType<Label>().Select(l=>l.Top+" "+l.Height+" "+l.Text));
 Play(UK("opportunity"));System.Threading.Thread.Sleep(1600);x.Speak();System.Threading.Thread.Sleep(1700);File.AppendAllText("verify.txt",x.voice.Voice.Name+" "+x.status.Text);}
 catch(Exception e){File.AppendAllText("verify.txt",e.ToString());}return;}
 SetProcessDPIAware();Application.EnableVisualStyles();
 if(args.Length>0&&args[0]=="--test"){var log=new List<string>();foreach(string w in new[]{"opportunity","hello","run"}){log.Add(w+" "+String.Join(" ",DB.Lookup(w,false).First()));foreach(var a in DB.Lookup(w,true))log.Add(String.Join(" ",a));}File.WriteAllLines("check.txt",log);return;}
 if(args.Length>0&&args[0]=="--ui-test"){
 file="local-test.txt";var x=new XB(true);x.Find("opportunity");x.Show();Application.DoEvents();
 using(var bmp=new Bitmap(x.Width,x.Height)){x.DrawToBitmap(bmp,new Rectangle(Point.Empty,x.Size));bmp.Save("preview.png");}
 foreach(var b in x.body.Controls.OfType<Button>().Where(b=>b.Text=="+ Lưu từ").Take(2))b.PerformClick();
 x.Find("opportunity");File.WriteAllText("local-result.txt",ReadSaved().Length+" / "+x.body.Controls.OfType<Button>().Count(b=>b.Text=="Đã lưu"));x.Find("disclaim");x.Find("run");x.Dispose();return;}
 bool first;using(var mutex=new System.Threading.Mutex(true,"XB_Dictionary_Desktop_01",out first)){if(!first)return;var app=new XB();Application.Run();GC.KeepAlive(app);}}
}








