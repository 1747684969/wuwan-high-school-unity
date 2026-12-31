
using System;
using System.Runtime.InteropServices;
public static class SeptemberAdapters {
    [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid id, out IntPtr factory);
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Description {
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string model;
        public uint vendor, device, subsystem, revision;
        public UIntPtr video, system, shared;
        public long luid;
        public uint flags;
    }
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Enum1(IntPtr self,uint i,out IntPtr adapter);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Describe(IntPtr self,out Description description);
    static T Fn<T>(IntPtr p,int slot) where T:class {
        return Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(p),IntPtr.Size*slot),typeof(T)) as T;
    }
    public static int Find() {
        var iid=new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
        IntPtr factory;
        Marshal.ThrowExceptionForHR(CreateDXGIFactory1(ref iid,out factory));
        int best=-1;
        try {
            var next=Fn<Enum1>(factory,12);
            for(uint i=0;i<64;i++) {
                IntPtr a;
                int result=next(factory,i,out a);
                if(result==unchecked((int)0x887a0002)) break;
                Marshal.ThrowExceptionForHR(result);
                try {
                    Description desc;
                    Marshal.ThrowExceptionForHR(Fn<Describe>(a,10)(a,out desc));
                    Console.WriteLine("DXGI #{0}  {1}  {2} MiB dedicated",i,desc.model,desc.video.ToUInt64()>>20);
                    if(desc.vendor==0x10de && (desc.flags&2)==0 && desc.video.ToUInt64()>=2147483648UL &&
                       String.Equals(desc.model,"NVIDIA GeForce RTX 3050 Laptop GPU",StringComparison.OrdinalIgnoreCase)) best=(int)i;
                } finally { Marshal.Release(a); }
            }
        } finally { Marshal.Release(factory); }
        if(best<0)throw new InvalidOperationException("Required NVIDIA RTX 3050 missing. Rendering stopped.");
        return best;
    }
}

public static class StartWuwan
{
    [STAThread] public static int Main(string[] args)
    {
        bool qa=args.Length==1 && (args[0]=="--verify" || args[0]=="--input");
        try
        {
            int idx=SeptemberAdapters.Find();
            if(idx!=0) throw new InvalidOperationException("RTX 3050 不是 DXGI 首选适配器。已停止启动。");
            if(args.Length==1 && args[0]=="--check")return 0;
            string root=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Unity");
            string exe=System.IO.Path.Combine(root,"高中模拟器.exe");
            if(!System.IO.File.Exists(exe))throw new System.IO.FileNotFoundException("请先完整解压缩，再运行启动器。");
            string options="-force-d3d11 -force-device-index "+idx+" -screen-width 1920 -screen-height 1080";
            if(qa)options+=" -screen-fullscreen 0 --school-"+(args[0]=="--verify"?"render":"input")+"-test -logFile \""+System.IO.Path.Combine(root,"acceptance.log")+"\"";
            else options+=" -screen-fullscreen 1 --school-practice";
            using(var p=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe,options)
                {WorkingDirectory=root,UseShellExecute=false}))
            {
                if(p==null)throw new InvalidOperationException("无法创建游戏进程。");
                if(qa){p.WaitForExit();return p.ExitCode;}
            }
            return 0;
        }
        catch(Exception e)
        {
            if(args.Length==0) System.Windows.Forms.MessageBox.Show(e.Message,"梧湾高中 · 启动检查");
            return 1;
        }
    }
}
