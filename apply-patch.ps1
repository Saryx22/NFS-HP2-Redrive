# Applies HP2-Redrive-EU.hp2patch to the original European image of Need for Speed: Hot Pursuit 2
# (US image: -Patch HP2-Redrive-US.hp2patch).
# Usage: powershell -ExecutionPolicy Bypass -File apply-patch.ps1 -Source "<original.iso>" -Target "HP2-Redrive-EU.iso" [-Patch HP2-Redrive-EU.hp2patch]
# The original is only read. Its length and SHA1 are checked first, the SHA1 of the result afterwards.
# Patch format: "HP2PATCH1", length + SHA1 of the original, length + SHA1 of the result, then gzip: blocks of (int64 position, int32 length, data), end = -1.
param([Parameter(Mandatory = $true)][string]$Source, [Parameter(Mandatory = $true)][string]$Target, [string]$Patch = '')
if (-not $Patch) { $Patch = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) 'HP2-Redrive-EU.hp2patch' }
Add-Type -TypeDefinition @'
using System; using System.IO; using System.IO.Compression; using System.Security.Cryptography; using System.Text;
public static class RedriveIntro {
    static void Set(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}
    public static byte[] ShortClip(Stream input,long offset){
        // Use the start of the player's own NFS intro. Keep MV30 and the silent audio blocks.
        input.Position=offset;
        byte[] source=new BinaryReader(input).ReadBytes(197038);
        var b=new byte[10240];
        Array.Copy(source,b,2048);
        Set(b,48,3); Set(b,52,5120); Set(b,60,5120); Set(b,140,3); Set(b,144,882);
        Set(b,372,5120); Set(b,388,5120); Set(b,392,5120);
        int pos=2048, index=2048+5128+3*890;
        Encoding.ASCII.GetBytes("idx1").CopyTo(b,index); Set(b,index+4,64);
        for(int i=0;i<4;i++){
            int from=i==0?2048:196148, size=i==0?5120:882, row=index+8+16*i;
            Array.Copy(source,from,b,pos,size+8); Set(b,pos+4,size);
            Array.Copy(source,from,b,row,4); Set(b,row+4,16); Set(b,row+8,pos-2044); Set(b,row+12,size);
            pos+=size+8;
        }
        Set(b,2040,index-2044); Set(b,4,index+64);
        using(var sha=SHA256.Create()){
            if(BitConverter.ToString(sha.ComputeHash(b)).Replace("-","")!="9E5641B7B6B23E581923C8B407C54FDDE2E81A17E8C69893803E65E88F6B7557")
                throw new InvalidDataException("Unexpected NFSINTRO_EN.AVI; could not create the short clip.");
        }
        return b;
    }
}
public static class Hp2PatchApply
{
    static byte[] Sha(string f) { using (var s = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20)) using (var h = SHA1.Create()) return h.ComputeHash(s); }

    public static string Finish(string dst,string verified)
    {
        bool eu=verified=="FAC7B8619C622B9A44B48E40E7554A6E8F6CFD80";
        if(!eu && verified!="C0AAE7E0DDD65383EC102ECF5D0F1CEEC3BE79AA") throw new InvalidDataException("Unknown Redrive base.");
        using(var file=new FileStream(dst,FileMode.Open,FileAccess.ReadWrite)){
            long shift=eu?0:2322432;
            byte[] clip=RedriveIntro.ShortClip(file,2847569920L-shift);
            // Change only the six EA movie payloads and their ZDIR lengths.
            foreach(long[] entry in new long[][]{
                new long[]{2477010944L,4723112L},
                new long[]{2480189440L,4723124L},
                new long[]{2483920896L,4723136L},
                new long[]{2487425024L,4723148L},
                new long[]{2490808320L,4723160L},
                new long[]{2494304256L,4723172L},

            }){
                file.Position=entry[0]-shift;file.Write(clip,0,clip.Length);
                file.Position=entry[1]-shift;file.Write(BitConverter.GetBytes(clip.Length),0,4);
            }
        }
        var expected=eu?"366C6D6C14B768999C45BC1A632B3D6FFA52424B":"CFE967B0CAE3BC3C0ABB6F27D0ABBD065DD987EE";
        if(BitConverter.ToString(Sha(dst)).Replace("-","")!=expected)throw new InvalidDataException("Final ISO check failed.");
        return "Done. Result verified: "+dst;
    }
    public static string Apply(string src, string patch, string dst)
    {
        using (var p = new FileStream(patch, FileMode.Open, FileAccess.Read))
        {
            var r = new BinaryReader(p); if (Encoding.ASCII.GetString(r.ReadBytes(9)) != "HP2PATCH1") return "ERROR: not an HP2 patch file.";
            long ls = r.ReadInt64(); byte[] hs = r.ReadBytes(20); long ld = r.ReadInt64(); byte[] hd = r.ReadBytes(20);
            if (new FileInfo(src).Length != ls || BitConverter.ToString(Sha(src)) != BitConverter.ToString(hs)) return "ERROR: this is not the expected original image (length or SHA1 differ).";
            File.Copy(src, dst, false); File.SetAttributes(dst, FileAttributes.Normal);
            using (var o = new FileStream(dst, FileMode.Open, FileAccess.ReadWrite)) using (var z = new GZipStream(p, CompressionMode.Decompress)) using (var zr = new BinaryReader(z))
            {
                o.SetLength(ld); while (true) { long pos = zr.ReadInt64(); if (pos < 0) break; int n = zr.ReadInt32(); var d = zr.ReadBytes(n); o.Position = pos; o.Write(d, 0, n); }
            }
            return BitConverter.ToString(Sha(dst)) == BitConverter.ToString(hd) ? Finish(dst,BitConverter.ToString(hd).Replace("-","")) : "ERROR: the result does not match the expected checksum.";
        }
    }
}
'@
$full = { param($x) if ([IO.Path]::IsPathRooted($x)) { $x } else { Join-Path (Get-Location) $x } }
$s = & $full $Source; $t = & $full $Target; $pf = & $full $Patch
if (-not (Test-Path $s)) { "ERROR: original not found: $s"; exit 1 }
if ((Test-Path $t) -and ((Resolve-Path $t).Path -eq (Resolve-Path $s).Path)) { 'ERROR: target and original are the same file.'; exit 1 }
'Checking and patching, this takes a few minutes ...'
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $t) { throw 'Choose a new target file.' }
$result = [Hp2PatchApply]::Apply($s, $pf, $t)
if ($result -like 'ERROR:*') { throw $result }
$result
