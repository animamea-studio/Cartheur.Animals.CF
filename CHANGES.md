# Changes

All notable changes to Cartheur.Animals.CF are documented here.

## Unreleased

### Development planning

- Added `DEVELOPMENT_PLAN.md`, establishing the migration path from the legacy behavioural oracle through a console runtime and Volatco/polyForth executive to safe M6309/INS8040-11 body control and KiCad/FreeCAD manufacturing work.

### Rhoda companion profile

- Established Rhoda as the default identity and described her as a fox-like, local conversational companion.
- Added `assets/runtime/personality/rhoda.aeon` with authored responses for identity, form, mood, local operation, memory boundaries, and quiet presence.
- Enabled the configured mood engine by default and exposed its current value to templates through the user `emotion` predicate.
- Registered Rhoda's personality file in the legacy App project for both Debug and Release deployment layouts.

### Runtime correctness

- Restored compatibility between mood-enabled conversations and the existing AEON matcher by retaining the established pattern/that/topic path format.
- Corrected alone-time tracking to use the last interaction time, and reset that timer when the user interacts.
- Corrected persistence to return total elapsed milliseconds.
- Aligned the `aeonalonetime` setting with the core's alone-time handling and added safe defaults for legacy configurations.
- Recreated the active user after default predicates load, so personality defaults are available from the first exchange.

### Preservation and documentation

- Added a versioned `assets/runtime/` copy of the runtime data, excluding generated binaries and mutable logs.
- Added Rhoda concept art at `assets/rhoda/rhoda-fox-companion-concept.png` and embedded it in the README.
- Expanded the README with legacy build context, runtime-asset guidance, the Rhoda profile, and its relationship to SMTWAA and the Cartheur Constellation.
- Added the FOX hardware-design archive as the `embodiment/animals-fox` Git submodule and documented the local-first embodiment boundary.
- Established the FOX repository's KiCad and FreeCAD migration entry points and its gated EVT/DVT/PVT manufacturing path for work with a China-based fabrication partner; the present hardware archive is explicitly not treated as a production release.
