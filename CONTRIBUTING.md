# Contributing

Bug reports and focused pull requests are welcome.

## Development setup

1. Install Stationeers, BepInEx 5.4, and StationeersLaunchPad 0.5.
2. Clone this repository into a convenient development directory.
3. Build with `dotnet build --configuration Release`, overriding `StationeersPath` if the game is not installed at the project default.
4. Copy or link the LaunchPad payload into `Documents\My Games\Stationeers\mods` if the repository itself is elsewhere.

Stationeers and its managed assemblies are proprietary dependencies and must not be committed or included in pull requests.

## Before submitting a change

- Run a clean Release build with zero errors and warnings.
- Run `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/ValidateRepository.ps1`.
- Test selected-device, batch, named-batch, and reference-ID reads.
- Test vanilla devices as well as subclasses supplied by other mods.
- Confirm native `PositionX`, `PositionY`, and `PositionZ` behavior is unchanged.
- Test save/reload and a dedicated server with a connected client using the same DLL.
- If changing virtual logic IDs, document the compatibility impact and migration path.

The Harmony installer examines every loaded `Device` subclass. Keep patches limited to the three custom coordinate logic values so unrelated device behavior remains vanilla.

## Bug reports

Include:

- Stationeers build
- BepInEx and StationeersLaunchPad versions
- Mod version and whether every peer has the same DLL
- Single-player, listen-server, or dedicated-server environment
- A minimal IC10 reproduction
- Relevant `Player.log` excerpt containing `[LogicWorldCoordinates]`
