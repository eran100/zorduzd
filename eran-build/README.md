# zorduzd-eran

Eran's build of the zorduzd BepInEx plugin, based on 0.4.0 plus the fixes on `telemetry-fixes`.

Version 0.4.5 identifies aircraft by the game's internal key (`jsonKey`), which is unique, instead of `aircraftName`,
which isn't: the FS-85C Bullshark mod also calls itself "FS-12 Revoker". The key is sent if `zorduzd.cfg` has a line for
it, otherwise the name is sent as before. The log shows both, so a new aircraft's key can be copied from there.
This replaces the Bullshark-only patch of 0.4.4. `zorduzd.cfg` here is a copy of the config in use, with a key line for
each known aircraft; the name lines stay, so an official build still works with it. `DCS.exe` is unchanged.

How to tell it from the official build:
- `BepInEx/LogOutput.log` shows `Loading [zorduzd-eran 0.4.5]` (official 0.4.0: `Loading [zorduzd 0.4.0]`).
- Windows file properties of `zorduzd.dll`, Details tab: product version `0.4.5-eran+<commit>`.

Build (needs the game installed; set `GameDir` if it isn't in the default Steam folder seen from WSL):

    dotnet build -c Release eran-build/zorduzd-eran.csproj

Then, with the game closed, back up and replace `BepInEx/plugins/Zorduzd/zorduzd.dll`.

Test the key lookup without the game: `dotnet run --project eran-build/test -- eran-build/zorduzd.cfg`
