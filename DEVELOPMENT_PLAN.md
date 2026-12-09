# Rhoda development plan

## Purpose

Evolve the preserved Windows Mobile companion into a local, inspectable, embodied Rhoda without losing the legacy machine's value as a behavioural reference. The immediate goal is not a feature-complete robot. It is a repeatable path from known conversational constants to a safe, testable physical prototype.

## Operating model

The work is split by responsibility, rather than by processor preference:

| Layer | Primary responsibility | Initial home |
| --- | --- | --- |
| Behavioural oracle | Preserve and characterize the Compact Framework/AEON responses and constants. | This repository |
| Portable companion runtime | Parse AEON assets, maintain explicit state, emit bounded intents, and run in a console simulator. | A future `rhoda-runtime` repository |
| Local executive | Run durable local state, event routing, scheduling, and policy using polyForth on Volatco where appropriate. | `rhoda-runtime` |
| Body controller | Translate approved intents into coordinated motor, light, sound, and sensor actions. | `animals-fox` |
| Peripheral/reflex controller | Own narrow, deterministic timing and locally safe responses; suitable for the INS8040-11. | `animals-fox` |
| Manufacturing record | Keep KiCad, FreeCAD, BOM, test fixtures, release outputs, and supplier evidence together. | `animals-fox` |

The processors are complementary. Volatco/polyForth is the local executive, not a direct motor driver. An M6309 can coordinate a richer body controller. An INS8040-11 is best used only where a small, bounded peripheral or reflex function is valuable. Every actuator path must have a local watchdog and safe stop independent of the conversational runtime.

## Near-term milestones

### 0. Freeze and characterize the legacy reference

- Record the test machine, SDK/toolchain version, target OS image, and runtime asset checksum.
- Define a small golden interaction suite: identity, greeting, mood predicate, unknown input, alone-time boundary, and persistence timing.
- Capture expected text and state transitions from the old machine. It is authoritative for behaviour constants, not animation performance.
- Keep edits to the legacy runtime minimal and version runtime-data changes in `assets/runtime/` first.

**Exit:** a reproducible corpus of inputs, expected replies, and selected state values.

### 1. Specify the portable runtime contract

- Write a versioned, transport-neutral event and intent protocol.
- Model inputs such as `speech_text`, `touch`, `presence`, `battery_state`, and `timer`; model outputs such as `speak`, `light`, `posture`, `gesture`, and `rest`.
- Make each intent bounded: duration, priority, cancellation rule, and safe fallback are explicit.
- Specify a small serial framing suitable for console simulation first and embedded links later.

**Exit:** protocol examples and replayable golden traces, with no hardware dependency.

### 2. Build a console simulator

- Load the versioned Rhoda assets and replay the golden interaction suite.
- Display current predicates/mood, event history, emitted intents, and safety rejections.
- Add a trace-record/replay mode so legacy, simulator, and hardware runs can be compared.
- Keep the simulator separate from the old Compact Framework UI; it is the migration test bench.

**Exit:** a developer can validate conversation and intent behaviour on a current computer.

### 3. Establish the executive and body boundary

- Prototype the executive in polyForth on Volatco with only state, scheduling, event routing, and durable local memory.
- Use an M6309 only for body coordination that benefits from it; avoid making it a second personality engine.
- Give the INS8040-11 one narrowly specified duty at a time (for example sensor scanning, LED timing, or a reflex interlock), with an electrical and protocol test for that duty.
- Require acknowledgement, heartbeat, timeout, and safe-stop semantics on each inter-processor link.

**Exit:** a bench harness demonstrates intent-to-body messages without an uncontrolled actuator.

### 4. Recover and evolve the physical design

- In `animals-fox`, migrate the useful EAGLE archive into reviewed KiCad source and create the mating enclosure/assembly in FreeCAD.
- Implement a bench power and motor test rig before integrating a soft body.
- Add battery, thermal, stall, communication-loss, and emergency-stop tests to the fixture plan.
- Progress through the documented EVT, DVT, and PVT gates; do not treat archived boards as ready for a China order.

**Exit:** a controlled body rig passes its safety and repeatability checks.

### 5. Integrate Rhoda deliberately

- Start with non-actuating feedback: console, status light, then sound.
- Add one gesture at a time, checked against the intent protocol and safe-stop behaviour.
- Re-run golden dialogue traces and body safety tests for each release.
- Package design sources, BOM, firmware versions, test records, and supplier deliverables as a matched release.

**Exit:** a pilot companion whose behaviour, hardware revisions, and manufacturing evidence are traceable.

## Decisions to retain

- The old Windows Mobile device remains a reference machine for behavioural constants only.
- Animation belongs in the new runtime/body environment, not in the legacy target.
- No cloud connection is required for core interaction.
- The conversational layer never directly controls PWM, power rails, charging, or motor direction.
- KiCad and FreeCAD are the authoritative editable design formats for manufacturing work.

## First deliverables

1. A legacy golden-trace file and a short capture procedure.
2. `rhoda-runtime` protocol note with event/intent examples.
3. A console trace replayer.
4. An `animals-fox` bench-harness plan and a KiCad/FreeCAD migration inventory.

