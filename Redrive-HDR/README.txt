HP2 Redrive HDR | speed.exe 0.18 | Windows + Vulkan | scRGB
EN
Enable Windows HDR on your primary display. Run HP2 Redrive - HDR.cmd.
Home opens ReShade. Set Display peak to the peak brightness of your display
(default 1000 nits). F8 toggles the filter while game HDR stays active.
Windows SDR white (80 to 480 nits) is read on startup. Restart after changes.
Use the normal speed.exe to skip the filter. Remove the CMD and Redrive-HDR
to uninstall this option. Do not combine with another ReShade installation.

DE
Windows-HDR am Hauptbildschirm einschalten und Vulkan im Spiel verwenden.
HP2 Redrive - HDR.cmd starten. Mit Pos1 unter Display peak die Spitzenhelligkeit
des Bildschirms einstellen (Vorgabe 1000 Nits). F8 schaltet den Filter um.
Nach einer Änderung der SDR-Helligkeit unter Windows das Spiel neu starten.
Normalstart ohne Filter mit speed.exe. Zum Entfernen nur die CMD-Datei
und Redrive-HDR löschen. Nicht mit einem zweiten ReShade kombinieren.

The ZIP includes ReShade64.dll from the standard installer at
https://reshade.me/downloads/ReShade_Setup_6.9.1.exe
SHA256 6a8c5eef0e68edc7cbc97d5bb215a765345bf02d945d2fd16d7807f77cc4a5a5
See ReShade-LICENSE.txt. No system-wide installation is needed.
Build the launcher from this directory with .NET Framework csc.exe
csc.exe /target:exe /r:System.Windows.Forms.dll /out:HDRProfil.exe HDRProfil.cs
