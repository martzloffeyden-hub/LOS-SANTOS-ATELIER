# Bring the Atelier to GTA V Enhanced

**You own GTA V Enhanced and want these mods there? You can make it happen, and you will not be doing it alone.**
Everything below was prepared without the game: the blockers are identified, the fix is written and compiled, and a
ready-to-paste prompt lets an AI coding assistant do the mechanical part with you. What we cannot do from here is the one
thing you can: run it in Enhanced and tell us what happens.

Every working port that comes back gets merged, released, and credited by name in the mod's README and release notes.

## Where each mod stands

| Mod | Compile status on Enhanced | What it needs |
|---|---|---|
| [Backup Dispatch](https://github.com/martzloffeyden-hub/GTA-BACKUP-DISPATCH) | blocked | Compat.cs: GTA.Vehicle.Create missing |
| [Breakdown LS](https://github.com/martzloffeyden-hub/GTA-BREAKDOWN-LS) | blocked | Compat.cs: GTA.Prop.Create and GTA.Vehicle.Create missing |
| [City Works LS](https://github.com/martzloffeyden-hub/GTA-CITY-WORKS) | blocked | Compat.cs: GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create |
| [Crash Evolution V](https://github.com/martzloffeyden-hub/GTA-CRASH-EVOLUTION) | blocked | Compat.cs: GTA.Vehicle.Create |
| [Dense Traffic LS](https://github.com/martzloffeyden-hub/GTA-DENSE-TRAFFIC) | blocked | Compat.cs: GTA.Vehicle.Create |
| [Extreme Weather](https://github.com/martzloffeyden-hub/GTA-EXTREME-WEATHER) | blocked | Compat.cs: GTA.Prop.Create missing |
| [Flying Car V](https://github.com/martzloffeyden-hub/GTA-FLYING-CAR) | blocked | Compat.cs: GTA.Input namespace and ControlAction (input API differs in Enhanced) |
| [FuelShock Titan](https://github.com/martzloffeyden-hub/GTA-FUELSHOCK) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [Glass UI Kit](https://github.com/martzloffeyden-hub/GTA-GLASS-UI) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [Human Traffic AI](https://github.com/martzloffeyden-hub/GTA-HUMAN-TRAFFIC-AI) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [InfernoPulse Cinematic](https://github.com/martzloffeyden-hub/GTA-INFERNOPULSE) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [Justice LS](https://github.com/martzloffeyden-hub/GTA-JUSTICE-LS) | blocked | Compat.cs: GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create |
| [Living Interiors](https://github.com/martzloffeyden-hub/GTA-LIVING-INTERIORS) | blocked | Compat.cs: Ped.Create, Ped.CreateRandom |
| [Living Los Santos](https://github.com/martzloffeyden-hub/GTA-LIVING-LOS-SANTOS) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [Los Santos Talk](https://github.com/martzloffeyden-hub/GTA-LOS-SANTOS-TALK) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [LS Callout Packs](https://github.com/martzloffeyden-hub/GTA-LSPDFR-CALLOUTS) | via Rage Bridge V | needs RPH/LSPDFR (Legacy only) or Rage Bridge V on Enhanced: test after Rage Bridge |
| [Mod Profiles](https://github.com/martzloffeyden-hub/GTA-MOD-PROFILES) | n/a | a Windows tool, not a game script: point it at your Enhanced folder and test |
| [Rage Bridge V](https://github.com/martzloffeyden-hub/GTA-RAGE-BRIDGE) | compiles | **highest-value test**: it replaces RAGE Plugin Hook and LSPDFR, which do not exist on Enhanced, so it may be the way to run LSPDFR callout plugins there. Build, go on duty, take a callout |
| [Real Ignition](https://github.com/martzloffeyden-hub/GTA-REAL-IGNITION) | blocked | Compat.cs: GTA.Ped.CreateRandom missing |
| [RealCrash V](https://github.com/martzloffeyden-hub/GTA-REALCRASH) | compiles | just build it for Enhanced (step 4) and run the ten-minute test |
| [Reality Engine V](https://github.com/martzloffeyden-hub/GTA-REALITY-ENGINE) | blocked | Compat.cs: namespace GTA.Input missing |
| [Road Law LS](https://github.com/martzloffeyden-hub/GTA-ROAD-LAW) | blocked | Compat.cs: Vehicle.Create, Ped.Create, Prop.Create |
| [Tactical Pursuit](https://github.com/martzloffeyden-hub/GTA-TACTICAL-PURSUIT) | blocked | Compat.cs: GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create missing |
| [Tow V](https://github.com/martzloffeyden-hub/GTA-TOW) | blocked | Compat.cs: GTA.Input namespace and ControlAction type missing (3 errors) |
| [Transit LS](https://github.com/martzloffeyden-hub/GTA-TRANSIT-LS) | blocked | Compat.cs: GTA.Blip.Create, GTA.Ped.Create, GTA.Ped.CreateRandom, GTA.Vehicle.Create |
| [LiDAR V](https://github.com/martzloffeyden-hub/GTA-LIDAR) | separate DirectX 12 build | test [v1.2.0-enhanced-exp.1](https://github.com/martzloffeyden-hub/GTA-LIDAR/blob/main/docs/ENHANCED_TESTING.md) |

*Compile status* comes from building each mod against ScriptHookVDotNet Enhanced 3.9.0. "Compiles" means the code is
already compatible on paper. Nobody has played any of these mods in Enhanced yet.

## Why most mods do not compile yet

The two ScriptHookVDotNet branches drifted apart, and nothing deeper than that is wrong:

| Purpose | GTA V Legacy (SHVDN 3.7 nightly) | GTA V Enhanced (SHVDN Enhanced 3.9) |
|---|---|---|
| Spawn a ped / vehicle / prop | `Ped.Create`, `Vehicle.Create`, `Prop.Create`, `Ped.CreateRandom` | `World.CreatePed`, `World.CreateVehicle`, `World.CreateProp`, `World.CreateRandomPed` |
| Map blip | `Blip.Create` | `World.CreateBlip` |
| Read a control | `GTA.Input.Controls.IsDisabledControlJustPressed(ControlType.PlayerControl, ControlAction.X)` | `Game.IsControlJustPressed(Control.X)` |

The signatures are identical. The control numbers are identical too: both enums use the game's `INPUT_*` index, so
`ControlAction.VehicleDuck` and `Control.VehicleDuck` are both `73`. On Legacy, the right-hand column exists but is marked
obsolete, and our builds treat warnings as errors. That is why the mods use the left-hand column.

> [!IMPORTANT]
> **The one trap:** in ScriptHookVDotNet, `Game.IsControlJustPressed` reads the *disabled* control state, the same as Legacy's
> `IsDisabledControlJustPressed`. `Game.IsEnabledControlJustPressed` is the counterpart of Legacy's `IsControlJustPressed`.
> Swap them and a key either stops working or fires while a menu has it disabled.

## The fix: one file, two editions

[`docs/enhanced/Compat.cs`](enhanced/Compat.cs) wraps every call above behind one name, with `#if SHVDN_ENHANCED` choosing
the edition at compile time. Legacy builds are byte-for-byte the same behaviour as today; Enhanced builds call the
Enhanced API. It compiles with zero warnings against both DLLs.

| Replace (Legacy code) | With |
|---|---|
| `Ped.Create(m, p, h)` | `Atelier.Compat.CreatePed(m, p, h)` |
| `Ped.CreateRandom(p)` | `Atelier.Compat.CreateRandomPed(p)` |
| `Vehicle.Create(m, p, h)` | `Atelier.Compat.CreateVehicle(m, p, h)` |
| `Prop.Create(m, p, d, g)` / `Prop.Create(m, p, r, d, g)` | `Atelier.Compat.CreateProp(...)` (same arguments) |
| `Blip.Create(p)` / `Blip.Create(p, r)` | `Atelier.Compat.CreateBlip(...)` |
| `Controls.IsControlJustPressed(ControlType.PlayerControl, a)` | `Atelier.Compat.JustPressed((int)a)` |
| `Controls.IsDisabledControlJustPressed(ControlType.PlayerControl, a)` | `Atelier.Compat.DisabledJustPressed((int)a)` |
| `Controls.IsDisabledControlPressed(ControlType.PlayerControl, a)` | `Atelier.Compat.DisabledPressed((int)a)` |
| `Controls.GetDisabledControlNormal(ControlType.PlayerControl, a)` | `Atelier.Compat.DisabledNormal((int)a)` |
| `Controls.DisableControlActionThisFrame(ControlType.PlayerControl, a, b)` | `Atelier.Compat.DisableThisFrame((int)a, b)` |

If a mod keeps `ControlAction` constants, turn them into `int` constants holding the same `INPUT_*` numbers and remove
`using GTA.Input;`. This was tried on Tow V: two lines changed, and the mod compiled for both editions.

## Do it yourself in five steps

You need Windows, the mod's source (`git clone` or *Code > Download ZIP*), and ScriptHookV + ScriptHookVDotNet **Enhanced**
installed in your Enhanced game (the community port by [Chiheb-Bacha](https://github.com/Chiheb-Bacha), 3.9.0 or newer).

1. **Copy** `Compat.cs` from this repository into the mod's `src\` folder.
2. **Replace** the calls listed in the table above, either by hand or with the AI prompt below.
3. **Check Legacy still builds.** If you also have Legacy, run `.\scripts\build.ps1 -GameDir "<GTA V Legacy>"`, which must end with `BUILD_OK`.
4. **Build for Enhanced** (PowerShell, from the mod folder; add `/r:` for any other DLL listed under `refs` in `build.json`, e.g. LemonUI):
   ```powershell
   $enh = "C:\Path\To\GTA V Enhanced"          # folder holding SHVDN Enhanced's ScriptHookVDotNet3.dll
   $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
   New-Item -ItemType Directory -Force build\enhanced | Out-Null
   & $csc /nologo /optimize+ /platform:x64 /target:library /define:SHVDN_ENHANCED /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Xml.dll /r:System.Xml.Linq.dll "/r:$enh\ScriptHookVDotNet3.dll" /out:build\enhanced\<AssemblyName>.dll src\*.cs
   ```
   `<AssemblyName>` is the `name` under `assemblies` in `build.json`. Copy the DLL and the mod's `.ini` into your Enhanced `scripts\` folder.
5. **Play it for ten minutes** and report with the [Enhanced port report form](https://github.com/martzloffeyden-hub/LOS-SANTOS-ATELIER/issues/new?template=enhanced_report.yml).

## The ten-minute test

1. Load story mode and open the ScriptHookVDotNet console. Check the mod loaded without an exception.
2. Do the first thing listed under **Controls** in the mod's README. For mods without controls, play near its subject for a few minutes: traffic, a bus stop, a storm.
3. Look at the mod's own log file (`scripts\<Mod>.log`, or its game-folder log). Lines that look like the README's description are a good sign. Any `ERROR` or exception is what we need most.
4. Note your FPS before and after enabling the mod.
5. Paste all of it in the report, even if everything worked. A plain "it works" from Enhanced is news nobody has yet.

## Prompt for your AI coding assistant

Open the mod folder in Claude Code (or any assistant that can edit files and run commands), copy `Compat.cs` into `src\`,
then paste this:

```text
You are porting a GTA V script mod (C#, ScriptHookVDotNet 3) so the same source compiles for GTA V Legacy
(SHVDN 3.7 nightly) and GTA V Enhanced (SHVDN Enhanced 3.9). src/Compat.cs is already present: it wraps the
APIs that differ, selected by #if SHVDN_ENHANCED. Do not edit Compat.cs.

1. Find every use of: Ped.Create, Ped.CreateRandom, Vehicle.Create, Prop.Create, Blip.Create, and of the
   GTA.Input namespace (Controls.*, ControlAction, ControlType).
2. Replace them with the Atelier.Compat equivalents:
   Ped.Create -> Atelier.Compat.CreatePed, Ped.CreateRandom -> CreateRandomPed, Vehicle.Create -> CreateVehicle,
   Prop.Create -> CreateProp, Blip.Create -> CreateBlip (same arguments);
   Controls.IsControlJustPressed(ControlType.PlayerControl, a) -> Atelier.Compat.JustPressed((int)a);
   Controls.IsDisabledControlJustPressed(...) -> DisabledJustPressed((int)a);
   Controls.IsDisabledControlPressed(...) -> DisabledPressed((int)a);
   Controls.GetDisabledControlNormal(...) -> DisabledNormal((int)a);
   Controls.DisableControlActionThisFrame(ControlType.PlayerControl, a, b) -> DisableThisFrame((int)a, b).
   Never map a "Disabled" call to a non-disabled one or the reverse.
3. If ControlAction constants or fields remain, change them to int holding the same value (the game's INPUT_*
   index, which equals (int)ControlAction.X) and remove "using GTA.Input;". Keep a comment with the control name.
4. Change nothing else: no renames, no refactors, no behaviour changes, no INI changes.
5. Build for Legacy with: .\scripts\build.ps1 -GameDir "<my Legacy folder>"  (skip if I do not have Legacy)
   It must end with BUILD_OK and zero warnings.
6. Build for Enhanced with csc and /define:SHVDN_ENHANCED against "<my Enhanced folder>\ScriptHookVDotNet3.dll",
   using the references listed in build.json, output build\enhanced\<AssemblyName>.dll. Fix compile errors
   by extending the same pattern; if an API has no Enhanced equivalent, stop and tell me which one.
7. Show me the full diff and the two build results.
```

## Send it back

- **It works, or partly works:** open a pull request on the mod's repository with your diff, and attach your report.
  We will merge it, release it as `vX.Y.0-enhanced`, and credit you.
- **It does not build or crashes:** open the [report form](https://github.com/martzloffeyden-hub/LOS-SANTOS-ATELIER/issues/new?template=enhanced_report.yml) anyway.
  A failing log tells us exactly which API to fix next.
- **Not comfortable with code?** Just test: open a [Port request](https://github.com/martzloffeyden-hub/LOS-SANTOS-ATELIER/issues/new?template=port_request.yml) and that mod gets ported first.

Thank you for testing. Every Enhanced port so far depends on someone like you.
