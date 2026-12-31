# Redrive integration for ZloiKILLER | HP2 Windows port 0.21 proposal

> [Full project permission for ZloiKILLER](https://github.com/Saryx22/NFS-HP2-Redrive/blob/main/PERMISSION.md) · No further approval from Saryx22 is needed.


Tested locally with [Redrive 1.2](https://github.com/Saryx22/NFS-HP2-Redrive/releases/tag/v1.2) on the US disc and [port 0.20](https://github.com/ZloiKILLER/nfshp2-port-win/tree/04140aa8237027682537793e7736eed42e347586). The author confirmed the reported visual issues were resolved in the local test build. Please verify against 0.21 before release.

For an optional Redrive mode, start with the extended tracks and texture changes in the 1.2 release. Keep its distinct Rocky model names to prevent missing road surfaces. Apply **both** changes below. The texture patch alone cannot remove the floating dune. This directory contains no HDR changes, game assets, port source or binaries.

## 1. Correct texture metadata during data preparation

From this directory, run PowerShell on an extracted Redrive 1.2 TRACKS directory. Choose a new output directory.

    .\Fix-Textures.ps1 -Tracks 'D:\Redrive\data\TRACKS' -Output '.\fixed'

Use the 18 output files in the Redrive data set. The script checks source hashes, expected bytes and output hashes against [changes.json](changes.json). Each edit lists the absolute byte offset, old hex, new hex and texture name. On other layouts match the records by name and validate their payloads before applying equivalent changes. Only the US baseline was tested.

| Track groups | Records | Change |
| --- | --- | --- |
| 11–16 | T_DIRTRD01, T_DIRTRDEND | Clear the swizzle flag on the linear 128×64 4-bit mip to remove the dark strip at the dirt turnoff. |
| 41–46 | TUNNEL3D | Same mip correction. |
| 41–46 | RD_MID2, RD_MID_LEAF2, RD_SHLDR1 | Clear the stale four-byte pixels_of reference at record offset +0x40 to use each texture’s own payload. |
| 61–66 | ROAD04, ROAD05, ROAD11, G_ROADWOOD | Same reference correction for lane and surface mismatches. |

60 metadata edits. Pixel data, geometry and collision remain unchanged. [Measurements](measurements.csv) compare green-channel means and standard deviations across original, 1.2 and corrected files.

## 2. Keep the joined Rocky routes separated at extended draw distances

[rocky_visibility.hpp](rocky_visibility.hpp) provides the standalone decision rule. The local build used equivalent logic directly in the visibility pass. For the port maintainer, the integration point in 0.20 is [find_visible_scenery](https://github.com/ZloiKILLER/nfshp2-port-win/blob/04140aa8237027682537793e7736eed42e347586/recomp/renderer/render/visibility.cpp).

1. Gate this behavior on Redrive if an explicit mode is available. Identify joined layouts 23 and 26 with rocky_layout using the section count, zone count and minimum section number.
2. After resolving the current camera zone, pass the normal global visibility request, layout match and presence of a nonempty current zone list to use_global_pass.
3. Use that result for **both** decisions. In zone mode, accept sections from the current or previous zone plus panorama 99. Skip global far-copy suppression in that mode. With no valid current zone, preserve the normal fallback.
4. Keep the requested far plane and LOD scaling. Raising draw distance should not expose terrain belonging to a disconnected route. Zone boundaries can still shorten distant views. Check transitions and ultrawide cameras.

## Test coverage

[CPU visibility results](visibility.txt) cover 100%, 200%, 400% and 600%, both Rocky layouts and both directions, 16:9. Each run sampled 704 road triangle centers, four headings and two pitches from 3 m above the surface. The simulated far plane was 750 m times the distance factor with matching LOD scaling.

Columns in order are downward slope, layout, direction, percent, views, missing zones, missing in-frustum road models, out-of-zone hits excluding 99, visible instance hits and sampled road bounds outside the frustum.

Across 90,112 simulated views, 96 sampled road bounds were outside the frustum. No in-frustum sampled road model was missing and no unlisted sector appeared. Live confirmation covered the reported issues. The full preset matrix was simulated. Retest GPU output, side views, camera transitions and each supported disc layout before shipping.
