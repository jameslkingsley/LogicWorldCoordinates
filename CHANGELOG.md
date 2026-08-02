# Changelog

All notable changes to Logic World Coordinates are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## Unreleased

## 0.1.0 - 2026-08-02

### Added

- `WorldPositionX`, `WorldPositionY`, and `WorldPositionZ` IC10 reads for every data-network device.
- Selected-device, batch, named-batch, network-enumeration, and reference-ID access.
- Dynamic support for vanilla and modded `Device` subclasses, including LibConstruct and Modular Consoles Reloaded devices.
- Compatibility with devices exposed through Logic Filter Bridge.
- Listen-server and dedicated-server support.

### Compatibility

- Preserved all native `PositionX`, `PositionY`, and `PositionZ` behavior.
