# NFS HP2 Redrive v1.1
**Need for Speed: Hot Pursuit 2 (EU and US) – longer tracks, sharper picture**

A mod by **[Saryx22](https://github.com/Saryx22)** for the PC recompilation **speed.exe (hp2recomp)**.

> **Works only with speed.exe.** Not for a real PS2 or PCSX2: the extended tracks need more memory than the original console has.
>
> Base patch tested with speed.exe 0.17 (SHA1 `99F1044F203A0ECF453EF93386FFEC628FACA5A0`).

## What it is
- The original game with four longer sprint tracks and sharper textures.
- No texture pack folder needed: everything is inside the game data and fits the game's 32 MB of memory. That is why only the most important textures are changed.
- Optional HDR highlights on Windows. The game executable stays untouched.

## Install (recommended)
You need speed.exe with the game installed from the **European disc** (SLES-50731) or the **US disc** (SLUS-20362). The game files on both discs are identical, so one installer fits both.

1. Download **`HP2-Redrive-v1.1.zip`** from the **Releases** page.
2. Unzip it **into your game folder** – the folder with `speed.exe` and `data`. Keep your backup folder when updating.
3. Double-click **`HP2 Redrive - Install.bat`**.
4. Start speed.exe. Done.

The installer first checks that every file it changes is the untouched original from the disc; if not, it changes nothing and says which file differs. It backs up the originals to `HP2-Redrive-backup`, writes the new files and checks each one. Settings and save games are not touched.
To remove the mod, double-click **`HP2 Redrive - Uninstall.bat`**. Full guide: `INSTALL.txt` in the ZIP.

After reinstalling or repairing the game with speed.exe, run the installer again.

For the startup update, run the current ZIP installer on your existing Redrive installation. Keep your backup folder.

### Optional HDR highlights
For **speed.exe 0.18**, Windows HDR and Vulkan on your primary display. From the ZIP, put `Redrive-HDR` and `HP2 Redrive - HDR.cmd` next to `speed.exe`. This also works with an existing Redrive or patched ISO installation. No need to reinstall the tracks.

Start **HP2 Redrive - HDR.cmd**. The launcher reads Windows SDR white and the primary display’s reported peak at startup. Missing or invalid peak data defaults to 1,000 nits. For manual calibration press **Home**, enable **Override automatic display peak** and adjust **Manual peak**. **F8** compares the filter with the game's own HDR. Restart after changing Windows SDR brightness. The filter expands highlights above SDR white, including bright surfaces. It cannot recover clipped detail.

Start `speed.exe` normally to skip the filter. To remove HDR, delete just the CMD and the Redrive-HDR folder. [ReShade 6.9.1](https://reshade.me/) is included in the ZIP under its [BSD license](Redrive-HDR/ReShade-LICENSE.txt).

## Alternative: patched disc image
For a finished ISO instead (e.g. for a fresh install):
1. You need the original disc image, European or US (both 3,121,184,768 bytes):

   | Disc | Patch file | MD5 of the original | SHA1 of the original |
   |---|---|---|---|
   | Europe (SLES-50731) | `HP2-Redrive-EU.hp2patch` | `B22226A880D981339A59B3FEE595A086` | `232176BD646196156D0621C99E0D29A5F0CD32EC` |
   | US (SLUS-20362) | `HP2-Redrive-US.hp2patch` | `46D29850B0BE374D7CD28A7CE71B6F73` | `6A9335758F8FAA1BD9E910EB4DB40B5AA279E968` |

2. Use the latest `apply-patch.ps1` for the startup change. Download the patch file for your disc (262 MB) and `apply-patch.ps1` from the **Releases** page into one folder and run in PowerShell:
   ```powershell
   powershell -ExecutionPolicy Bypass -File apply-patch.ps1 -Source "<original.iso>" -Target "HP2-Redrive-EU.iso"
   ```
   For the US disc add `-Patch HP2-Redrive-US.hp2patch` and name the target `HP2-Redrive-US.iso`.
   The script checks the original before patching and the result afterwards. The original is only read, never changed.
3. Install the new ISO with speed.exe as usual. Result: 3,541,624,832 bytes, MD5 `CAE221B9F5BC67A2B22BB65AF564EDB9` (US: `4CB43D058F2964D5EC8DF1CD388CD403`).

## What I changed

### 1. Longer tracks (both directions, I and II)
| Track | Length |
|---|---|
| Rocky Canyons | 5.3 → **9.3 mi** (8.5 → 15.0 km) |
| Autumn Crossing | 9.5 → **12.6 mi** (15.3 → 20.3 km) |
| Tropical Circuit | 9.4 → **13.7 mi** (15.2 → 22.0 km) |
| Mediterranean Paradise | 9.2 → **9.5 mi** (14.8 → 15.3 km; start 130 m back, finish behind the jump bridge) |

Lengths are measured from start line to finish line. The original menu shows higher figures for some tracks (Tropical Circuit: 13.2 mi) than the road actually has.

![Track select: Tropical Circuit, 13.7 mi, with the new map](img/track_select_tropical_circuit.jpg)

- *Why:* the sprints are short cut-outs of a larger world. The missing roads already exist in the circuits of the same region, at the same position, so the joins have no seams.
- Rebuilt to match: opponent lines, traffic, police (radar cars, roadblocks), barriers, menu and HUD maps, track lengths. Real shortcuts stay open.
- Career target times follow the measured driving time.

### 2. Sharper textures – same colours, more detail
- **Road asphalt:** made from a real road scan (CC0, Poly Haven and ambientCG) with 256 colours instead of 16, matched to the original colour and brightness. The texture size stays at 256×256, so it keeps the look of the game.

  ![Road asphalt before and after (Mediterranean Paradise): original texture, NFS HP2 Redrive road scan](img/asphalt_before_after.png)
- **Wooden bridges, ramps, paving, dirt paths:** the original texture enlarged 2× (Lanczos). These are the surfaces you see up close; a little sharper, they match the new asphalt and everything looks all of a piece.

  ![Dirt path before and after (Autumn Crossing): original texture, enlarged 2×](img/dirt_path_before_after.png)
- **Sky:** Cloud bands twice as wide and high, less banding.
- **Distant mountains:** 2× upscaled. Colours original.

### 3. Small things
- **Car reflections** come from each track's own sky, so a sunset reflects a sunset.
- **Autumn trees:** brightness matched between tree types.
- **HUD map:** start/finish bars half as long. They were wider than the road.

### 4. Fixes

- Startup skips the EA logo. The Black Box logo and the original Need for Speed intro stay intact.

- **Scenic Drive I:** Fixed the flickering tree line by the sawmill.
- **Flickering trees** (a glitch of the original game): in Tropical and Autumn some trees and tree walls stood inside each other in exactly the same plane and flickered while driving. They are moved apart (1.2 m at most); three doubled trees in Autumn Crossing now sit at one height.
- **Sky:** seams in the dome closed.
- **Mountain backdrop:** the light stripe at the seam of the Mediterranean mountains removed.

## Notes for the speed.exe author
- **Memory:** the extended tracks need more than the original 32 MB budget leaves; it works because speed.exe keeps frame buffers outside the PS2 RAM. At least 0.3 MB stays free on every track (tightest: Rocky II and Autumn). On a real PS2 or in PCSX2 Rocky is about 0.6 MB short.
- **Rocky I/II:** I renumbered all world sections to 100+, because at `draw_distance >= 200` speed.exe appends sections 0–89. If that logic changes, Rocky is the track to check.
- **Game quirks that need a program change:** a "II" track shows the length of the "I" track in the menu; both directions share one HUD map bar angle; Challenge "II" loads the forward data file of the day weather.
- **Changed archive entries:** `TRACKB*`, `TEX*TRACK` / `TEX*LOCATION`, `GLOBALB` (track table, lengths, map window), `FRONTB` (menu maps, target times), `INGAMEB` (start-line texture).

## Patch format
`HP2PATCH1` header, length + SHA1 of the original, length + SHA1 of the result, then gzip-compressed blocks (`int64` position, `int32` length, data), terminated by `-1`. `apply-patch.ps1` verifies the base result, builds a short transition locally from your NFS intro, then verifies the final ISO. It is the complete reader (plain PowerShell 5.1, no extra tools).

## More projects by Saryx22

[Ocarina Retimed](https://github.com/Saryx22/Ocarina-Retimed) · [SMW Rerun](https://github.com/Saryx22/SMW-Rerun) · [All projects](https://github.com/Saryx22#readme)

## 🏎️ Running low on fuel

Longer roads, sharper textures and countless hours in the garage. If you enjoyed the ride, feel free to help keep the engine running.

[☕ Refuel the developer](https://ko-fi.com/saryx22)
