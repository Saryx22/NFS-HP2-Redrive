using System;
using System.Runtime.InteropServices;
public static class HP2White {
 [StructLayout(LayoutKind.Sequential,Size=72)] struct Path {
  public uint lo,hi,id,mode,flags,targetLo,targetHi,targetId;
 }
 [StructLayout(LayoutKind.Sequential,Size=64)] struct Mode { public uint type; }
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Name {
  public uint type,size,lo,hi,id;
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name;
 }
 [StructLayout(LayoutKind.Sequential)] struct White { public uint type,size,lo,hi,id,level; }
 [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint f,out uint p,out uint m);
 [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint f,ref uint p,[Out] Path[] a,ref uint m,[Out] Mode[] b,IntPtr t);
 [DllImport("user32.dll",EntryPoint="DisplayConfigGetDeviceInfo")] static extern int ReadName(ref Name s);
 [DllImport("user32.dll",EntryPoint="DisplayConfigGetDeviceInfo")] static extern int ReadWhite(ref White s);
 public static int Nits(string primary){
  uint p,m;
  if(GetDisplayConfigBufferSizes(2,out p,out m)!=0) return 0;
  Path[] paths=new Path[p];
  if(QueryDisplayConfig(2,ref p,paths,ref m,new Mode[m],IntPtr.Zero)!=0) return 0;
  for(int i=0;i<p;i++){
   Path x=paths[i];
   Name n=new Name{type=1,size=84,lo=x.lo,hi=x.hi,id=x.id};
   if(ReadName(ref n)!=0 || n.name!=primary)continue;
   White w=new White{type=11,size=24,lo=x.targetLo,hi=x.targetHi,id=x.targetId};
   if(ReadWhite(ref w)==0) return (int)Math.Round(w.level*0.08);
  }
  return 0;
 }

 public static int Main(string[] args){
  try{
   string root=AppDomain.CurrentDomain.BaseDirectory;
   string dir=System.IO.Directory.GetParent(root.TrimEnd(System.IO.Path.DirectorySeparatorChar)).FullName;
   if(!System.IO.File.Exists(System.IO.Path.Combine(dir,"speed.exe")) || !System.IO.Directory.Exists(System.IO.Path.Combine(dir,"data")))
    throw new Exception("Place Redrive-HDR next to speed.exe and data.");
   string ini=System.IO.Path.Combine(dir,"hp2.ini");
   if(System.IO.File.Exists(ini) && System.Text.RegularExpressions.Regex.IsMatch(System.IO.File.ReadAllText(ini),@"(?im)^\s*renderer\s*=\s*d3d11\b"))
    throw new Exception("Select Vulkan in the game settings and restart via the HDR launcher.");
   string primary=System.Windows.Forms.Screen.PrimaryScreen.DeviceName;
   int white=Nits(primary);
   if(white<80 || white>480) throw new Exception("Check Windows HDR on your primary display. SDR white must be between 80 and 480 nits.");
   string path=System.IO.Path.Combine(root,"Filter","Display.fxh");
   string data="#define HP2_WHITE "+white+".0\n";
   if(!System.IO.File.Exists(path)||System.IO.File.ReadAllText(path)!=data)
     System.IO.File.WriteAllText(path,data,System.Text.Encoding.ASCII);
   Console.WriteLine("Windows SDR white: "+white+" nits. Press Home to adjust peak brightness.");
   if(args.Length==1 && args[0]=="--check")return 0;
   var info=new System.Diagnostics.ProcessStartInfo(System.IO.Path.Combine(dir,"speed.exe"));
   info.UseShellExecute=false;
   info.WorkingDirectory=dir;
   info.EnvironmentVariables["VK_ADD_LAYER_PATH"]=root.TrimEnd(System.IO.Path.DirectorySeparatorChar);
   info.EnvironmentVariables["RESHADE_BASE_PATH_OVERRIDE"]=root;
   info.EnvironmentVariables["HP2_HDR"]="1";
   info.EnvironmentVariables["VK_INSTANCE_LAYERS"]="VK_LAYER_reshade";
   info.EnvironmentVariables["HP2_DXGIPRESENT"]="0";
   using(var game=System.Diagnostics.Process.Start(info)){
    Console.WriteLine("HP2 "+game.Id);
    game.WaitForExit();
    return game.ExitCode;
   }
  }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
 }
}