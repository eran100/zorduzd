# zorduzd-eran 0.4.3.1

Eran's build of the zorduzd BepInEx plugin: 0.4.3 (branch `telemetry-fixes`) plus one change, the speedbrake signal.
It does not contain the aircraft key lookup of 0.4.4 and 0.4.5. `DCS.exe` and `zorduzd.cfg` are unchanged.

The speedbrake value was always 0 with the game's 3D HUD, which is the default: the plugin looked for the 2D throttle
gauge, and the game deactivates that gauge in 3D HUD mode, so the search never found it. The search now includes
inactive gauges and takes the one that belongs to the player's aircraft.

How to tell it from the official build:
- `BepInEx/LogOutput.log` shows `Loading [zorduzd-eran 0.4.3.1]` (official 0.4.0: `Loading [zorduzd 0.4.0]`).
- After spawning, the log shows `Speedbrake telemetry: <aircraft> has airbrake: True` or `False`.
- Windows file properties of `zorduzd.dll`, Details tab: product version `0.4.3.1-eran+<commit>`.

Build (needs the game installed; set `GameDir` if it isn't in the default Steam folder seen from WSL):

    dotnet build -c Release eran-build/zorduzd-eran.csproj

Then, with the game closed, back up and replace `BepInEx/plugins/Zorduzd/zorduzd.dll`.
