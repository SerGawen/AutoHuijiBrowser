import os
import subprocess
import time

ROOT = os.path.dirname(os.path.abspath(__file__))
EXE = os.path.join(ROOT, "dist", "AutoHuijiBrowser.exe")
if not os.path.exists(EXE):
    EXE = os.path.join(ROOT, "AHB-dist", "AutoHuijiBrowser.exe")

p = subprocess.Popen([EXE], cwd=os.path.dirname(EXE))
print("pid", p.pid)
time.sleep(10)
alive = p.poll() is None
print("alive_after_10s", alive, "exitcode", p.poll())
if alive:
    p.terminate()
    try:
        p.wait(timeout=5)
    except subprocess.TimeoutExpired:
        p.kill()
    print("terminated")
