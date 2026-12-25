#!/usr/bin/env python3
"""Compile the storage list/row against narrow test doubles.
Not a Unity compilation or a replacement for Unity's EditMode/PlayMode tests.
Requires Python 3, mcs, mono. Outputs only to a temporary directory.
"""
from pathlib import Path
import subprocess, tempfile
root = Path(__file__).resolve().parents[2]
u = root / 'Assets/Runtime/Assembly-CSharp/Unturned'
with tempfile.TemporaryDirectory(prefix='u3-marco2-') as tmp:
    tmp = Path(tmp)
    output = tmp / 'Marco2Tests.exe'
    sources = [u/'Sleek/SleekStorageItemList.cs', u/'Sleek/SleekStorageItemRow.cs', u/'Inventory/ItemJar.cs',
               Path(__file__).with_name('Doubles.cs'), Path(__file__).with_name('Tests.cs')]
    subprocess.run(['mcs', '-langversion:latest', '-out:' + str(output)] + list(map(str, sources)), check=True)
    subprocess.run(['mono', str(output)], check=True)
