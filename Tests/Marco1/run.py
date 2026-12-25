#!/usr/bin/env python3
"""Compile actual list/row and extracted inventory methods against narrow test doubles.
Not a Unity compilation or a replacement for Unity's EditMode/PlayMode tests.
Requires Python 3, mcs, mono. Outputs only to a temporary directory.
"""
from pathlib import Path
import subprocess, tempfile
root = Path(__file__).resolve().parents[2]
u = root / 'Assets/Runtime/Assembly-CSharp/Unturned'
s = (u / 'UI/Player/PlayerDashboardInventoryUI.cs').read_text()
names = ['startDrag', 'stopDrag', 'setItemsEnabled', 'isNearbyItemAvailable',
'onSelectedNearbyItem', 'onGrabbedNearbyItem', 'cancelNearbyInteraction', 'removeNearbyItem',
'onItemDropRemoved', 'resetNearbyDrops', 'updateBoxAreas', 'updatePivot',
'refreshDraggedVisualPosition', 'updateDraggedItem', 'createElementForNearbyDrop',
'updateNearbyDrops', 'onPlacedItem', 'onClickedDuringDrag', 'onRightClickedDuringDrag',
'closeSelection', 'onSelectedItem', 'PlayInventoryAudio']
import re
methods = []
for name in names:
    match = re.search(r'^\t\t(?:private|public) static [^\n]+\b' + name + r'\([^\n]*\)\n\t\t\{', s, re.M)
    if not match:
        raise RuntimeError('Missing production method: ' + name)
    # All inventory methods have a closing brace at exactly two tabs.
    end = s.index('\n\t\t}', match.end()) + len('\n\t\t}')
    methods.append(s[match.start():end])
with tempfile.TemporaryDirectory(prefix='u3-marco1-') as tmp:
    tmp = Path(tmp)
    extracted = tmp / 'InventoryMethods.cs'
    extracted.write_text('using System.Collections.Generic; using UnityEngine; using UnityEngine.Profiling;\nnamespace SDG.Unturned { public partial class PlayerDashboardInventoryUI {\n' + '\n'.join(methods) + '\n}}\n')
    output = tmp / 'Marco1Tests.exe'
    sources = [u/'Sleek/SleekNearbyItemList.cs',u/'Sleek/SleekNearbyItemRow.cs',u/'Inventory/ItemJar.cs',
               Path(__file__).with_name('Doubles.cs'),Path(__file__).with_name('Tests.cs'),extracted]
    subprocess.run(['mcs','-define:DEDICATED_SERVER','-langversion:latest','-out:'+str(output)] + list(map(str,sources)),check=True)
    subprocess.run(['mono',str(output)],check=True)
