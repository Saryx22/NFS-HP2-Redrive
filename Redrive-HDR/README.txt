HP2 Redrive HDR | speed.exe 0.18 | Windows + Vulkan | scRGB
EN
Enable Windows HDR on your primary display. Run HP2 Redrive - HDR.cmd.
The launcher reads Windows SDR white and the primary display peak on startup.
If DXGI reports no usable peak (100-10000 nits), the target is 1000 nits.
Home > Override automatic display peak > Manual peak (nits) for manual adjustment.
Uncheck to return to automatic mode. F8 toggles the filter. Restart after display changes.
Use the normal speed.exe to skip the filter. Remove the CMD and Redrive-HDR
to uninstall this option. Do not combine with another ReShade installation.

DE
Windows-HDR am Hauptbildschirm einschalten und Vulkan im Spiel verwenden.
HP2 Redrive - HDR.cmd starten. Der Starter liest SDR-Weiß und Spitzenhelligkeit
des Hauptbildschirms aus. Fehlt ein gültiger Spitzenwert, gelten 1000 Nits.
Manuell über Pos1 > Override automatic display peak > Manual peak (nits).
Für Automatik den Haken entfernen. F8 schaltet den Filter um.
Nach Änderungen der Anzeigeeinstellungen das Spiel neu starten.
Normalstart ohne Filter mit speed.exe. Zum Entfernen nur die CMD-Datei
und Redrive-HDR löschen. Nicht mit einem zweiten ReShade kombinieren.

The ZIP includes ReShade64.dll from the standard installer at
https://reshade.me/downloads/ReShade_Setup_6.9.1.exe
SHA256 6a8c5eef0e68edc7cbc97d5bb215a765345bf02d945d2fd16d7807f77cc4a5a5
See ReShade-LICENSE.txt. No system-wide installation is needed.
Build the launcher from this directory with .NET Framework csc.exe
csc.exe /target:exe /r:System.Windows.Forms.dll /out:HDRProfil.exe HDRProfil.cs
