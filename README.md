# PlayerTracker+

Gorilla Tag mod (Steam, BepInEx 5) that draws a line behind every monke, in the same color as the monke. The lines don't fade, so you can see everywhere someone has been. Only you can see them.

A player's line goes away when they leave the room.

Only use it in modded or private rooms. Mods in public lobbies can get you banned.

## Install

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) x64.
2. Build it with the .NET SDK:

   ```
   dotnet build -c Release -p:GameDir="path to Gorilla Tag"
   ```

3. Copy `bin/Release/netstandard2.1/PlayerTrackerPlus.dll` into `BepInEx/plugins`.

To remove it, delete the dll.

## Not tested yet

VR headsets and rooms with other players. Let me know if something breaks.
