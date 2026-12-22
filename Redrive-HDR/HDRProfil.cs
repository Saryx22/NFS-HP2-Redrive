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

 // DXGI_OUTPUT_DESC1: read the small-area peak, not MaxFullFrameLuminance.
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct OutputInfo {
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name;
  public int left,top,right,bottom,attached,rotation;
  public IntPtr monitor;
  public uint bits,colorSpace;
  public float rx,ry,gx,gy,bx,by,wx,wy,min,peak,full;
 }
 [DllImport("dxgi.dll",ExactSpelling=true)]
 static extern int CreateDXGIFactory1(ref Guid iid,out IntPtr factory);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]
 delegate int Enumerate(IntPtr self,uint index,out IntPtr item);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]
 delegate int Describe(IntPtr self,out OutputInfo desc);
 static Delegate Method(IntPtr obj,int slot,Type type){
  return Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj),slot*IntPtr.Size),type);
 }
 static float ReadPeak(string primary){
  Guid factoryId=new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
  Guid outputId=new Guid("068346e8-aaec-4b84-add7-137f513f77a1");
  IntPtr factory;
  if(CreateDXGIFactory1(ref factoryId,out factory)<0)return 0;
  try {
   // IDXGIFactory::EnumAdapters and IDXGIAdapter::EnumOutputs
   var adapters=(Enumerate)Method(factory,7,typeof(Enumerate));
   for(uint i=0;;i++){
    IntPtr adapter;
    if(adapters(factory,i,out adapter)<0)break;
    try {
     var outputs=(Enumerate)Method(adapter,7,typeof(Enumerate));
     for(uint j=0;;j++){
      IntPtr output;
      if(outputs(adapter,j,out output)<0)break;
      try {
       IntPtr output6;
       if(Marshal.QueryInterface(output,ref outputId,out output6)<0)continue;
       try {
        OutputInfo info;
        var describe=(Describe)Method(output6,27,typeof(Describe)); // IDXGIOutput6::GetDesc1
        if(describe(output6,out info)>=0 && info.attached!=0 &&
           String.Equals(info.name,primary,StringComparison.OrdinalIgnoreCase))return info.peak;
       }finally{Marshal.Release(output6);}
      }finally{Marshal.Release(output);}
     }
    }finally{Marshal.Release(adapter);}
   }
  }finally{Marshal.Release(factory);}
  return 0;
 }
 public static int SelectPeak(float reported){
  return reported>=100 && reported<=10000 ? (int)Math.Round(reported) : 1000;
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
   float raw=0;
   try{raw=ReadPeak(primary);}catch(ExternalException e){Console.WriteLine(e.Message);}
   int peak=SelectPeak(raw);
   string path=System.IO.Path.Combine(root,"Filter","Display.fxh");
   string data="#define HP2_WHITE "+white+".0\n#define HP2_PEAK "+peak+".0\n";
   if(!System.IO.File.Exists(path)||System.IO.File.ReadAllText(path)!=data)
     System.IO.File.WriteAllText(path,data,System.Text.Encoding.ASCII);
   Console.WriteLine("Windows SDR white: "+white+" nits. Peak: "+peak+" nits ("+(raw>=100 && raw<=10000 ? "DXGI" : "fallback")+"). Home: manual override.");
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