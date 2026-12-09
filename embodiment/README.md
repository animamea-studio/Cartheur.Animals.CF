# Rhoda embodiment boundary

`animals-fox/` is a Git submodule containing the FOX hardware-design archive. It is a useful starting point for Rhoda's future physical embodiment: it contains an AP3429-based 3.3 V power design and a TB6612FNG dual-motor-driver reference. It is not a manufacturing release.

## Compatibility boundary

Rhoda's conversational runtime and the physical controller must remain separate:

- The AEON runtime may express high-level, non-safety-critical intents such as `rest`, `turn-toward`, `explore`, or `acknowledge`.
- A dedicated embedded controller translates approved intents into motor, light, audio, and sensor behaviour.
- The embedded controller owns motor limits, watchdogs, battery protection, thermal limits, and a safe-stop state. Conversational output must never directly set PWM, direction, or power-rail control.
- The first embodiment should continue Rhoda's local-first principle: basic companion behaviour must work without a cloud dependency.

No runtime-to-controller protocol is implemented in this repository yet. The first integration artifact should be a versioned, testable command contract and simulator before a motor is driven by the companion runtime.

## Source of manufacturing truth

KiCad/FreeCAD migration, manufacturing gates, and fabrication-package requirements are maintained with the physical design in the [`animals-fox` submodule](animals-fox/):

- [KiCad electrical migration](animals-fox/kicad/README.md)
- [FreeCAD mechanical migration](animals-fox/freecad/README.md)
- [Manufacturing path](animals-fox/MANUFACTURING.md)

The next shared deliverable remains a versioned runtime-to-controller command contract and simulator, before any companion software can request physical motion.
