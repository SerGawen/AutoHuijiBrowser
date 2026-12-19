import os
import shutil

ROOT = os.path.dirname(os.path.abspath(__file__))
BUILD = os.path.join(ROOT, "build", "AHB")
WF = os.path.join(ROOT, "build", "WikiFunctions", "WikiFunctions.dll")
DIST = os.path.join(ROOT, "dist")
LIB = os.path.join(ROOT, "lib")

os.makedirs(DIST, exist_ok=True)

for f in ["AutoHuijiBrowser.exe"]:
    shutil.copy2(os.path.join(BUILD, f), os.path.join(DIST, f))
shutil.copy2(WF, os.path.join(DIST, "WikiFunctions.dll"))
shutil.copy2(os.path.join(LIB, "Newtonsoft.Json.dll"), os.path.join(DIST, "Newtonsoft.Json.dll"))

appcfg = os.path.join(ROOT, "AWB", "app.config")
if os.path.exists(appcfg):
    shutil.copy2(appcfg, os.path.join(DIST, "AutoHuijiBrowser.exe.config"))

for fn in ["LICENSE", "NOTICE", "README.md", "AHB-CHANGES.md", "Default.huiji.xml", "AWB_UI_中英对照表.tsv"]:
    src = os.path.join(ROOT, fn)
    if os.path.exists(src):
        shutil.copy2(src, os.path.join(DIST, fn))

print("packaged:", DIST)
for fn in sorted(os.listdir(DIST)):
    print("  ", fn, os.path.getsize(os.path.join(DIST, fn)))
