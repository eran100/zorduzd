# zorduzd-eran

Eran's build of the zorduzd BepInEx plugin, based on 0.4.0 plus the fixes on `telemetry-fixes`.

Version 0.4.4 adds one change: the FS-85C Bullshark mod reports its aircraftName as "FS-12 Revoker", so the plugin
sends "FS-85C Bullshark" for it (matched on jsonKey `F85C`). The mapping in `zorduzd.cfg` needs a line for that name.

How to tell it from the official build:
- `BepInEx/LogOutput.log` shows `Loading [zorduzd-eran 0.4.4]` (official 0.4.0: `Loading [zorduzd 0.4.0]`).
- Windows file properties of `zorduzd.dll`, Details tab: product version `0.4.4-eran+<commit>`.

Build (needs the game installed; set `GameDir` if it isn't in the default Steam folder seen from WSL):

    dotnet build -c Release eran-build/zorduzd-eran.csproj

Then, with the game closed, back up and replace `BepInEx/plugins/Zorduzd/zorduzd.dll`.
