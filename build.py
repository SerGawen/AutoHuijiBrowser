"""Build AutoHuijiBrowser (AHB) from source without MSBuild.

Requires Python 3, Roslyn csc.exe (Visual Studio 2022 Build Tools or VS) and
ResGen.exe (Windows SDK / .NET Framework SDK). Tool paths can be overridden
with the AHB_CSC and AHB_RESGEN environment variables.
"""
import glob
import os
import re
import shutil
import subprocess
import sys
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(ROOT, "build")
LIB = os.path.join(ROOT, "lib")
NS = "{http://schemas.microsoft.com/developer/msbuild/2003}"
os.makedirs(OUT, exist_ok=True)


def find_tool(env_name, candidates, patterns, names):
    configured = os.environ.get(env_name)
    if configured and os.path.exists(configured):
        return configured
    for path in candidates:
        if os.path.exists(path):
            return path
    for pattern in patterns:
        matches = sorted(glob.glob(pattern))
        if matches:
            return matches[-1]
    for name in names:
        found = shutil.which(name)
        if found:
            return found
    print("ERROR: cannot find %s. Set %s to its full path." % (names[0], env_name))
    sys.exit(1)


CSC = find_tool(
    "AHB_CSC",
    [
        r"C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
    ],
    [
        r"C:\Program Files (x86)\Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\18\*\MSBuild\Current\Bin\Roslyn\csc.exe",
    ],
    ["csc.exe", "csc"],
)

RESGEN = find_tool(
    "AHB_RESGEN",
    [
        r"C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\ResGen.exe",
        r"C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\x64\ResGen.exe",
    ],
    [
        r"C:\Program Files (x86)\Microsoft SDKs\Windows\*\bin\NETFX 4.8 Tools\ResGen.exe",
        r"C:\Program Files (x86)\Microsoft SDKs\Windows\*\bin\NETFX 4.8 Tools\x64\ResGen.exe",
    ],
    ["resgen.exe", "resgen"],
)


def run(args, cwd=None):
    r = subprocess.run(args, cwd=cwd, capture_output=True)
    if r.returncode != 0:
        print("FAIL:", " ".join(str(a) for a in args[:6]))
        print((r.stdout or b"").decode("gbk", errors="replace")[-4000:])
        print((r.stderr or b"").decode("gbk", errors="replace")[-4000:])
        sys.exit(r.returncode or 1)
    return r


def proj_items(proj):
    tree = ET.parse(proj)
    r = tree.getroot()
    files = [e.get("Include", "") for e in r.iter(NS + "Compile")]
    resx = [e.get("Include", "") for e in r.iter(NS + "EmbeddedResource") if e.get("Include", "").lower().endswith(".resx")]
    refs = [e.get("Include", "") for e in r.iter(NS + "Reference")]
    defines = []
    for e in r.iter(NS + "DefineConstants"):
        if e.text:
            defines.append(e.text.strip())
    rootns = ""
    assembly = ""
    startup = ""
    for g in r.iter(NS + "RootNamespace"):
        rootns = (g.text or "").strip()
    for g in r.iter(NS + "AssemblyName"):
        assembly = (g.text or "").strip()
    for g in r.iter(NS + "StartupObject"):
        startup = (g.text or "").strip()
    return files, resx, refs, defines, rootns, assembly, startup


def build(projdir, projname, extra_refs, target, outdir):
    proj = os.path.join(projdir, projname)
    files, resx, refs, defines, rootns, assembly, startup = proj_items(proj)
    tree = ET.parse(proj)
    resx_nodes = {e.get("Include", ""): e for e in tree.getroot().iter(NS + "EmbeddedResource")}
    print("===", assembly, "compile", len(files), "resources", len(resx), "===")
    os.makedirs(outdir, exist_ok=True)

    resargs = []
    for rel in resx:
        src = os.path.join(projdir, rel.replace("\\", os.sep))
        node = resx_nodes.get(rel)
        dep = node.find(NS + "DependentUpon") if node is not None else None
        logical = rel.replace("\\", ".").rsplit(".", 1)[0]
        if dep is not None and dep.text:
            dep_path = os.path.join(os.path.dirname(src), dep.text.replace("\\", os.sep))
            if os.path.exists(dep_path):
                dep_text = open(dep_path, encoding="utf-8-sig", errors="replace").read()
                m = re.search(r"\b(?:public|internal)\s+(?:sealed\s+|partial\s+|static\s+|abstract\s+)*class\s+(\w+)", dep_text)
                if m:
                    prefix = os.path.dirname(rel).replace("\\", ".")
                    logical = (prefix + "." if prefix else "") + m.group(1)
        name = rootns + "." + logical + ".resources"
        dst = os.path.join(outdir, name)
        run([RESGEN, src, dst], cwd=projdir)
        resargs.append("/resource:" + dst + "," + name)

    objs = []
    for rel in files:
        p = os.path.join(projdir, rel.replace("\\", os.sep))
        if not os.path.exists(p):
            print("MISSING SOURCE:", rel)
            sys.exit(1)
        objs.append(p)

    framework = [
        "System.dll", "System.Core.dll", "System.Data.dll", "System.Drawing.dll",
        "System.Web.dll", "System.Windows.Forms.dll", "System.Xml.dll",
        "System.Configuration.dll",
    ]
    refargs = []
    for rf in refs:
        if rf.startswith("System") or rf.lower() in ("system.configuration", "microsoft.mshtml"):
            continue
        # external assemblies resolved by simple name from lib/ or outdir
        p = os.path.join(LIB, rf.split(",")[0] + ".dll")
        if not os.path.exists(p):
            p = os.path.join(outdir, rf.split(",")[0] + ".dll")
        if os.path.exists(p):
            refargs.append("/r:" + p)
    refargs += ["/r:" + x for x in framework]
    refargs += ["/r:" + x for x in extra_refs if os.path.exists(x)]

    defs = ";".join(dict.fromkeys(sum([d.split(";") for d in defines], [])))
    outpath = os.path.join(outdir, target)
    args = [
        CSC, "/nologo", "/target:" + ("winexe" if target.lower().endswith(".exe") else "library"),
        "/platform:x86", "/optimize+", "/langversion:7.3",
        "/out:" + outpath,
    ]
    if defs:
        args.append("/define:" + defs)
    if startup:
        args.append("/main:" + startup)
    args += refargs + resargs + objs
    run(args, cwd=projdir)
    print("BUILT:", outpath, os.path.getsize(outpath))


if __name__ == "__main__":
    # stub assembly for mshtml types referenced by the source but not shipped
    stubs = os.path.join(ROOT, "stubs")
    os.makedirs(stubs, exist_ok=True)
    stub_mshtml = os.path.join(stubs, "Microsoft.mshtml.cs")
    if not os.path.exists(stub_mshtml):
        print("MISSING SOURCE:", stub_mshtml)
        sys.exit(1)
    run([CSC, "/nologo", "/target:library", "/out:" + os.path.join(stubs, "Microsoft.mshtml.dll"), stub_mshtml], cwd=stubs)

    # generate SvnInfo.cs if absent
    sv = os.path.join(ROOT, "WikiFunctions", "SvnInfo.cs")
    if not os.path.exists(sv):
        with open(sv, "w", encoding="utf-8") as f:
            f.write("""namespace WikiFunctions { public static partial class Variables {
private const string m_Revision = "1 (2026-12-19)"; } }
""")

    wf_out = os.path.join(OUT, "WikiFunctions")
    build(os.path.join(ROOT, "WikiFunctions"), "WikiFunctions.csproj",
          [os.path.join(LIB, "Newtonsoft.Json.dll"), os.path.join(stubs, "Microsoft.mshtml.dll")],
          "WikiFunctions.dll", wf_out)

    awb_out = os.path.join(OUT, "AHB")
    build(os.path.join(ROOT, "AWB"), "AutoWikiBrowser.csproj",
          [os.path.join(LIB, "Newtonsoft.Json.dll"), os.path.join(stubs, "Microsoft.mshtml.dll"),
           os.path.join(wf_out, "WikiFunctions.dll")],
          "AutoHuijiBrowser.exe", awb_out)
