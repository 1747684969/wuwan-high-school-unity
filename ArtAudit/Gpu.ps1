# Read DXGI before launching. Enumeration does not create any render devices.
$ErrorActionPreference='Stop'
if (-not ('SeptemberAdapters' -as [type])) {
Add-Type -TypeDefinition @'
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
    static T Fn<T>(IntPtr p,int slot) where T:Delegate {
        return Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(p),IntPtr.Size*slot));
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
                       desc.model.IndexOf("RTX 3050",StringComparison.OrdinalIgnoreCase)>=0) best=(int)i;
                } finally { Marshal.Release(a); }
            }
        } finally { Marshal.Release(factory); }
        if(best<0)throw new InvalidOperationException("Required NVIDIA RTX 3050 missing. Rendering stopped.");
        return best;
    }
}
'@
}
$gpuIndex = [SeptemberAdapters]::Find()
Write-Host "Using DXGI adapter $gpuIndex"
