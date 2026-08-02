# Logic World Coordinates

Logic World Coordinates is a [StationeersLaunchPad](https://stationeerslaunchpad.github.io/) mod that exposes every data-network device's authoritative world position to IC10 without changing the meaning of vanilla `PositionX`, `PositionY`, or `PositionZ`.

It adds three readable logic values:

- `WorldPositionX`
- `WorldPositionY`
- `WorldPositionZ`

These values work with selected devices, batches, named batches, reference IDs, devices imported through Logic Filter Bridge, and `Device` subclasses supplied by mods such as LibConstruct and Modular Consoles Reloaded.

## Requirements

- Stationeers
- BepInEx 5.4.23.3
- StationeersLaunchPad 0.5.0
- The same mod version installed on the server and every connected client

Version 0.1.0 targets the Stationeers build current on 2 August 2026. Stationeers updates can change internal APIs used by the runtime Harmony patches.

## Installation

1. Install BepInEx and StationeersLaunchPad.
2. Download the release archive and extract it into `Documents\My Games\Stationeers\mods`.
3. Confirm the resulting layout contains `LogicWorldCoordinates\About\About.xml` and `LogicWorldCoordinates\LogicWorldCoordinates.dll`.
4. Enable the mod through LaunchPad and start the game.

Dedicated servers and joining clients must all use the same release. This mod adds no printable item or placeable structure.

## IC10 usage

Selected-device reads:

```ic10
l r0 d0 WorldPositionX
l r1 d0 WorldPositionY
l r2 d0 WorldPositionZ
```

Batch reads:

```ic10
lb r0 HASH("StructureGasSensor") WorldPositionX Average
lb r1 HASH("StructureGasSensor") WorldPositionY Average
lb r2 HASH("StructureGasSensor") WorldPositionZ Average
```

Named-batch reads:

```ic10
lbn r0 HASH("StructureGasSensor") HASH("Outside Sensor") WorldPositionX Average
lbn r1 HASH("StructureGasSensor") HASH("Outside Sensor") WorldPositionY Average
lbn r2 HASH("StructureGasSensor") HASH("Outside Sensor") WorldPositionZ Average
```

Network enumeration and reference-ID reads:

```ic10
l r0 db:0 StackSize
move r1 0

loop:
bge r1 r0 done
get r2 db:0 r1
ld r3 r2 WorldPositionX
ld r4 r2 WorldPositionY
ld r5 r2 WorldPositionZ
add r1 r1 1
j loop

done:
yield
j done
```

The names are IC10 constants backed by documented virtual `LogicType` values:

- `WorldPositionX = 60000`
- `WorldPositionY = 60001`
- `WorldPositionZ = 60002`

Numeric or user-defined aliases work too, although the names above are recommended.

## Coordinate semantics and precision

Values come from `Thing.Position`, the position used by Stationeers simulation, saves, and multiplayer synchronization. The coordinate represents the device placement pivot/origin and is returned without rounding.

Stationeers stores this position as three 32-bit floats. IC10 receives the exact float value converted to a double; the conversion loses no additional precision but cannot exceed the source precision. Approximate resolution is:

| Distance from world origin | Resolution |
| ---: | ---: |
| 100 m | 0.0076 mm |
| 1 km | 0.061 mm |
| 10 km | 0.98 mm |
| 100 km | 7.8 mm |

Use a tolerance when comparing coordinates, particularly for rotated structures. Do not rely on exact floating-point equality when grouping devices into rows or columns.

## Compatibility

At startup and again after prefab loading, the mod discovers every loaded class derived from Stationeers `Device` and patches its coordinate read path. This includes subclasses that do not call the vanilla base implementation.

No compile-time dependency is required for:

- [LibConstruct](https://github.com/StationeersCommunityMods/LibConstruct)
- Modular Consoles Reloaded
- [Logic Filter Bridge](https://github.com/jameslkingsley/LogicFilterBridge)

LibConstruct board-device relocation updates Stationeers' authoritative position, so coordinate reads change immediately when a compatible modular device is moved.

## Limitations

- Version 0.1.0 exposes the custom values to IC10. Physical Logic Reader dropdowns and Stationpedia enumerate the fixed vanilla `LogicType` enum and will not list these virtual values.
- All peers need the mod because IC10 source containing the custom names cannot compile without their registered constants.
- Another mod using virtual logic IDs `60000`-`60002` would conflict. Logic World Coordinates logs known IC10 constant collisions during startup.
- Coordinates identify a device's placement pivot, not its physical bounds, connector location, or centre of mass.

## Building from source

The project targets `netstandard2.1` and references assemblies from a local Stationeers installation. No game or BepInEx binaries are committed.

The default game path is `D:\SteamLibrary\steamapps\common\Stationeers`:

```powershell
dotnet build --configuration Release
```

Override it when necessary:

```powershell
dotnet build --configuration Release -p:StationeersPath='E:\Games\Stationeers'
```

The build installs the only loadable copy of `LogicWorldCoordinates.dll` into the repository root. LaunchPad scans enabled mod directories recursively, so generated copies under `bin` and `obj` are deleted after compilation.

Create a GitHub-ready release archive with:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Package.ps1 -StationeersPath 'E:\Games\Stationeers'
```

The archive is written to `artifacts/LogicWorldCoordinates-0.1.0.zip` and contains the standard LaunchPad mod directory.

## Troubleshooting

- Search `Player.log` or a LaunchPad debug package for `[LogicWorldCoordinates]`.
- Confirm only one `LogicWorldCoordinates.dll` exists below the enabled mod directory.
- Confirm the server and every client have matching DLLs.
- If IC10 reports `Unknown reagent or prefab`, confirm the mod loaded before compiling the program.
- If coordinates appear slightly different for aligned devices, compare them with a tolerance appropriate to their distance from the world origin.

Please include the Stationeers build, BepInEx version, LaunchPad version, multiplayer environment, minimal IC10 reproduction, and relevant log excerpt in bug reports.

## Public identifiers

- Mod ID: `com.james.logicworldcoordinates`
- Assembly: `LogicWorldCoordinates.dll`
- Virtual logic IDs: `60000`, `60001`, `60002`

## License

Logic World Coordinates is available under the [MIT License](LICENSE).
