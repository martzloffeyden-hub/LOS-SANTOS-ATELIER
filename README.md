<p align="center"><img src="docs/media/banner.png" alt="Los Santos Atelier - open-source GTA V mods built by one player and Claude" width="100%"></p>

<p align="center"><a href="https://martzloffeyden-hub.github.io/LOS-SANTOS-ATELIER/"><b>Open the interactive map</b></a> &nbsp;·&nbsp; <a href="#the-mods">The mods</a> &nbsp;·&nbsp; <a href="#how-they-talk">How they talk</a> &nbsp;·&nbsp; <a href="#key-map">Key map</a> &nbsp;·&nbsp; <a href="#how-this-was-built">How this was built</a></p>

---

**Los Santos Atelier** is a set of 13 single-player mods for *Grand Theft Auto V* that turn Los Santos into a city that keeps running when you are not looking: traffic with personalities, buses on real routes, road works, trials, storms, breakdowns, police who remember your car. Each mod is its own repository with source, tests, a release zip and an honest status. Together they share state and react to each other.

| | |
|---|---|
| Mods | 13 (7 field-tested in a real game) |
| C# written | 23,786 lines, compiled with zero warnings |
| Automated checks | 3,912, run on every build |
| Game | GTA V Legacy (story mode), ScriptHookVDotNet 3 |
| License | MIT, every repository |

## The mods

### City life

The streets, the traffic and the people who use them.

| Mod | What it does | Status | Checks |
|---|---|---|---|
| **[City Works LS](https://github.com/martzloffeyden-hub/GTA-CITY-WORKS)** | Road works, modular buildings and storm-killed traffic signals that change Los Santos over time | Loaded in game | 69 |
| **[Dense Traffic LS](https://github.com/martzloffeyden-hub/GTA-DENSE-TRAFFIC)** | Real extra cars beyond the engine traffic cap, following clock, district and rain. | Loaded in game | 45 |
| **[Human Traffic AI](https://github.com/martzloffeyden-hub/GTA-HUMAN-TRAFFIC-AI)** | 60 driver personalities, self-starting street scenes, real speed limits and police stops | Field-tested | 14 |
| **[Living Interiors](https://github.com/martzloffeyden-hub/GTA-LIVING-INTERIORS)** | Bars, offices and clinics fill with staff and customers by hour; building doors open | Loaded in game | 3136 |
| **[Living Los Santos](https://github.com/martzloffeyden-hub/GTA-LIVING-LOS-SANTOS)** | Pedestrians keep a daily rhythm, remember your face, film accidents and help the injured | Field-tested | 24 |
| **[Transit LS](https://github.com/martzloffeyden-hub/GTA-TRANSIT-LS)** | Drive or ride LS Transit and Dashound buses between the 49 shelters the game places | Loaded in game | 239 |

### Law & order

Police, courts and the rules of the road, played from both sides.

| Mod | What it does | Status | Checks |
|---|---|---|---|
| **[Justice LS](https://github.com/martzloffeyden-hub/GTA-JUSTICE-LS)** | Arrests become persistent court cases, prison buses and courthouse protests | Loaded in game | 72 |
| **[Road Law LS](https://github.com/martzloffeyden-hub/GTA-ROAD-LAW)** | Speeding, red lights and wrong-way driving get you cited by patrols and cameras | Field-tested | 110 |
| **[Tactical Pursuit](https://github.com/martzloffeyden-hub/GTA-TACTICAL-PURSUIT)** | Police must see or hear you: lose them and they search where they think you are. | Field-tested | 63 |

### Driving

What happens to cars: crashes, breakdowns, towing, and flight.

| Mod | What it does | Status | Checks |
|---|---|---|---|
| **[Crash Evolution V](https://github.com/martzloffeyden-hub/GTA-CRASH-EVOLUTION)** | Every real crash swaps your car for the next one in an 18-tier chain. | Field-tested | 30 |
| **[Flying Car V](https://github.com/martzloffeyden-hub/GTA-FLYING-CAR)** | Any land vehicle becomes an eVTOL, sized from its real mass and dimensions | Field-tested | 33 |
| **[Tow V](https://github.com/martzloffeyden-hub/GTA-TOW)** | Tow any vehicle behind yours on a ball-joint bar: one button to hitch, one to unhitch. | Loaded in game | 14 |

### Workshop

Tools for the modder: profiles, UI kit, engine settings.

| Mod | What it does | Status | Checks |
|---|---|---|---|
| **[LiDAR V](https://github.com/martzloffeyden-hub/GTA-LIDAR)** | Seven real LiDAR sensors simulated shot by shot, rendered live in Direct3D 11, recorded as PCD/PLY/TUM. | Field-tested | 63 |

**Status** means what the project owner's own play sessions proved, read from each mod's log: *field-tested* = many gameplay events over several sessions; *loaded in game* = it ran, little gameplay recorded; *experimental* = compiles and passes its checks, not played yet. Each README says exactly what was seen.

## How they talk

No mod references another. They publish small values with `AppDomain.CurrentDomain.SetData` and read them with `GetData`, so any subset works and nothing breaks when a mod is missing. A few of the links:

```mermaid
flowchart LR
  CityWorksLS["City Works LS"]
  DenseTrafficLS["Dense Traffic LS"]
  JusticeLS["Justice LS"]
  LivingInteriors["Living Interiors"]
  RoadLawLS["Road Law LS"]
  TacticalPursuit["Tactical Pursuit"]
  LivingInteriors -- "LivingInteriors.Inside" --> DenseTrafficLS
  TacticalPursuit -- "TacticalPursuit.Phase" --> LivingInteriors
  TacticalPursuit -- "TacticalPursuit.Lkp" --> LivingInteriors
  TacticalPursuit -- "TacticalPursuit.Phase" --> RoadLawLS
  CityWorksLS -- "CityWorks.DeadSignals" --> RoadLawLS
  JusticeLS -- "Justice.Warrant" --> RoadLawLS
  LivingInteriors -- "LivingInteriors.Tip" --> TacticalPursuit
  LivingInteriors -- "LivingInteriors.Crowd" --> TacticalPursuit
```

Three house rules hold across the whole set:

- **Nothing a mod creates can kill the player.** Fire, explosions, storm debris, crashes and street fights are NPC-only; mods that create hazards give the player and their car temporary proofs and remove only the proofs they set. Police reacting to your crimes stays lethal: that is the game, not the mod.
- **Restrictions apply to NPCs, not to you.** The one deliberate exception is Road Law LS, which fines and stops the player because that was the point.
- **Everything is reversible.** Installers back up what they replace and never overwrite your settings; uninstallers move files aside instead of deleting them.

## Key map

All default bindings in one place, so you can combine mods without collisions:

<details><summary>34 bindings</summary>

| Keys | Mod | Action |
|---|---|---|
| A / D (steering) | Flying Car V | Turn (bank in the manual law) |
| Accelerator / Brake | Flying Car V | Forward / backward flight |
| Ctrl | Flying Car V | Descend |
| Ctrl+Alt+B | Justice LS | Demo: send an escorted prison bus toward the nearer of courthouse or prison |
| Ctrl+Alt+F | Flying Car V | Switch between ASSISTED and MANUAL flight law |
| Ctrl+Alt+G | City Works LS | Demo: find a vacant lot and post a permit; press again near the site to advance one construction phase |
| Ctrl+Alt+I | LiDAR V | LiDAR sensor on/off |
| Ctrl+Alt+J | Justice LS | Set the courthouse to where you stand, facing the doors; the position and facing are written to the INI |
| Ctrl+Alt+L (configurable) | Transit LS | In a bus: start a shift on a line, press again to change line before the first stop, press twice to end the shift. While waiting: change line or stop waiting. Otherwise: show career summary. |
| Ctrl+Alt+M | Crash Evolution V | Turn the mod on or off (always off at game start) |
| Ctrl+Alt+O | LiDAR V | LiDAR menu |
| Ctrl+Alt+P | Justice LS | Demo: turn a high-profile trial into verdict day (verdict in 30 game minutes if the court is sitting) |
| Ctrl+Alt+Shift+M | Crash Evolution V | Start a new run: tier 1 car, crash counter to zero, mod enabled (refused during a mission) |
| Ctrl+Alt+U | LiDAR V | PLY snapshot |
| Ctrl+Alt+V | Flying Car V | Unfold the kit (at the wheel, stopped) or fold it back (on the ground) |
| Ctrl+Alt+X | Flying Car V | Fire the ballistic parachute (in flight) |
| Ctrl+Shift+G | City Works LS | Demo: open a road work site on the street in front of you |
| Ctrl+Shift+P | Living Los Santos | Show a status line: day phase, tracked pedestrians, conversations, witnesses, incidents |
| Ctrl+Shift+T | Living Los Santos | Toggle the mod on/off (releases all tracked pedestrians when turned off) |
| Ctrl+Shift+Z | City Works LS | Demo: kill the signals at the nearest signalized intersection within 160 m |
| E (INPUT_CONTEXT) | Living Interiors | Enter a building facade, leave through the front door, or use the service exit when prompted |
| Gamepad L3+A (Cross) | Flying Car V | Parachute |
| Gamepad L3+R3 | Flying Car V | Unfold / fold the kit |
| Gamepad L3+RB (R1) | Flying Car V | Switch flight law |
| Gamepad left stick up / down | Flying Car V | Climb (arms the rotors) / descend |
| Gamepad RT (R2) / LT (L2) | Flying Car V | Forward / backward |
| I | Human Traffic AI | Show or hide the inspector HUD (counters and the closest driver's personality) |
| J (configurable, [Keys] EngineOnOff) | Road Law LS | Cut or restart the engine during a traffic stop (only active during a stop) |
| L (configurable) | Transit LS | Driver: open/close the doors. On foot at a shelter: wait for the bus. Rider: board, then ring for the next stop. |
| O | Human Traffic AI | Turn the mod on or off; also re-enables it after an error shutdown |
| R (keyboard) / B or Circle (gamepad), INPUT_VEH_CIN_CAM | Tow V | Unhitch the towed vehicle (driver seat, 5 km/h or less) |
| Shift | Flying Car V | Climb; first press arms the rotors and takes off |
| U | Human Traffic AI | Cycle mode: Realistic, Balanced, Chaos (no modifier keys held) |
| X (keyboard) / A or Cross (gamepad), INPUT_VEH_DUCK | Tow V | Hitch the nearest vehicle behind you (driver seat, 5 km/h or less) |

</details>

## Compatibility

| Mod | GTA V Legacy | GTA V Enhanced |
|---|---|---|
| City Works LS | supported | blocked by GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create |
| Crash Evolution V | supported | blocked by GTA.Vehicle.Create |
| Dense Traffic LS | supported | blocked by GTA.Vehicle.Create |
| Flying Car V | supported | blocked by GTA.Input namespace and ControlAction (input API differs in Enhanced) |
| Human Traffic AI | supported | compiles against SHVDN Enhanced 3.9.0, not run yet |
| Justice LS | supported | blocked by GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create |
| Living Interiors | supported | blocked by Ped.Create, Ped.CreateRandom |
| Living Los Santos | supported | compiles against SHVDN Enhanced 3.9.0, not run yet |
| Road Law LS | supported | blocked by Vehicle.Create, Ped.Create, Prop.Create |
| Tactical Pursuit | supported | blocked by GTA.Ped.Create, GTA.Prop.Create, GTA.Vehicle.Create missing |
| Tow V | supported | blocked by GTA.Input namespace and ControlAction type missing (3 errors) |
| Transit LS | supported | blocked by GTA.Blip.Create, GTA.Ped.Create, GTA.Ped.CreateRandom, GTA.Vehicle.Create |
| LiDAR V | supported | experimental DirectX 12 build (v1.2.0-enhanced-exp.1) |

Most Enhanced blockers are the same few APIs (`Ped.Create`, `Vehicle.Create`, `Prop.Create`, `GTA.Input`) that ScriptHookVDotNet Enhanced does not expose yet; a shared shim over the native spawn functions would unlock most of the list. Every PC owner of GTA V Enhanced also owns Legacy, where the script-mod ecosystem lives.

## Install several at once

1. Install [ScriptHookV](http://www.dev-c.com/gtav/scripthookv/) and [ScriptHookVDotNet 3 nightly](https://github.com/scripthookvdotnet/scripthookvdotnet-nightly/releases) (some mods also list [LemonUI](https://github.com/LemonUIbyLemon/LemonUI/releases)).
2. Download the release zip of each mod you want, unblock it, copy its `scripts` folder into your GTA V folder.
3. Check the key map above if you combine many. Story mode only: never load script mods in GTA Online.

## How this was built

Every mod here comes from one player working with Claude (Anthropic) in Claude Code, between November 9 and November 28, 2026. The work split the same way every time.

**The project owner** came up with each mod and decided what it should feel like. They set the rules the whole set follows: nothing a mod creates may kill the player, and restrictions apply to NPCs only. They played every build on a mid-range laptop with integrated graphics, so every feature had to fit a small frame budget. They also sent designs back when the game proved them wrong. For example, the first Tow V controls were a key chord and then a double horn press, and the double press fired twice in the first test. The owner asked for two separate one-button controls that also work on a gamepad, and that is what shipped.

**Claude** wrote the code, the test benches and the documentation. Where the game's behaviour was not documented, Claude measured it. LiDAR V timed shape tests inside the running game before choosing its design. Rage Bridge V reimplements the public plugin API of RAGE Plugin Hook and LSPDFR from the calls existing plugins make, without copying their code. Each mod keeps its game logic in a pure `*Rules.cs` file, and a console bench tests that file without the game, so a build fails unless every check passes and the compiler reports zero warnings.

**This publication was Claude's work too.** Claude did the following, under the owner's brief:

- Audited about thirty project folders and found the current source of each mod by matching its compiled DLL, hash for hash, against the copy installed in the game.
- Translated the code comments and all in-game text from French to English with a tool that rejects any translation that alters a format placeholder.
- Rebuilt every mod from scratch, warnings treated as errors, and ran its tests.
- Read each mod's game log to state its real status, and scanned each repository for private data and game files before pushing.
- Generated the banners, READMEs and release zips from facts it had checked against the code.

Claude Opus led the work and Claude Sonnet agents prepared the individual mods.

**What is not here.** Some projects stayed private on purpose. An asset pipeline built with another AI tool is not part of this set. Neither is a car pack modelled on a real content creator's vehicles, nor the configuration of a third-party vehicle-logo pack. Nothing here contains Rockstar's files.

**Read the status badges.** Some mods were played for days. Others ran only once, and a few have never been played. Each README says which, and quotes the evidence from the mod's own log.

## Legal

An independent, non-commercial fan project, not affiliated with or endorsed by Rockstar Games or Take-Two Interactive. *Grand Theft Auto* and *GTA V* are trademarks of Take-Two Interactive. No repository contains game files; the mods use the game you own at runtime. Code is MIT-licensed.
