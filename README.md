# PlayerTracker+

Every monke leaves a permanent streak behind them, matched to their fur color. Follow one to see everywhere that player has been. Nobody else in the room can see the streaks.

When a player leaves the room, their streak goes with them.

Works on the Steam version of Gorilla Tag with BepInEx 5.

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
