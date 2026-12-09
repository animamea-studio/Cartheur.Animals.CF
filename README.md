# Cartheur.Animals.CF

Cartheur.Animals.CF is a preserved emotional virtual-pet prototype for Windows Mobile 6 Standard. It presents a text-based conversational animal whose replies are driven by an AEON personality knowledge base, conversation context, and experimental mood and reinforcement-learning components.

## Project status

This is a legacy .NET Compact Framework 3.5 application intended primarily for preservation, investigation, and future porting. It is not a modern .NET application: building and deploying it requires the historical Windows Mobile toolchain, including Visual Studio 2008 and the Windows Mobile 6 Standard SDK.

The checked-in projects import `Microsoft.CompactFramework.CSharp.targets`; current `dotnet` SDKs do not provide that target and cannot build the solution. There are currently no automated tests or continuous-integration workflow in this repository.

## Solution layout

- `Cartheur.Animals.CF` — the Compact Framework core: AEON parsing and response generation, text normalization, personality and mood logic, utilities, and reinforcement-learning experiments.
- `Cartheur.Animals.CF.Gui` — the Windows Forms interface for conversation and response inspection.
- `Cartheur.Animals.CF.App` — the Windows Mobile application entry point and deployment project.
- `Boagaphish.CF` — Compact Framework neural-network and learning support used by the application.
- `EmotionalToysInstaller` — the legacy installer project.

## Runtime assets

The application runtime assets are present in the App project's output layout:

- `Cartheur.Animals.CF.App/bin/Debug/`
- `Cartheur.Animals.CF.App/bin/Release/`

These folders contain the personality knowledge bases (`.aeon`), XML configuration, learning maps, databases, and log/transcript files. The application expects this layout at runtime; in particular, configuration is read from `config/Settings.xml` beside the executable.

`bin/` is ignored by Git under the repository's standard Visual Studio ignore rules. Consequently, although these assets are available in this working copy, they are not represented in a fresh clone by the tracked source alone. Before distributing or migrating the project, preserve the asset folders in a versioned location or provide a separately versioned, checksummed runtime bundle.

### Versioned runtime-data copy

The canonical, versioned copy of the runtime data now lives in [`assets/runtime/`](assets/runtime/). It is copied from `Cartheur.Animals.CF.App/bin/Debug/` and contains the `add`, `config`, `db`, `map`, `mindpixel`, `personality`, `reductions`, and `update` directories. It deliberately excludes generated executables, DLLs, PDBs, and mutable log/transcript files.

At the time of this copy, the Debug and Release `.aeon`, XML, map, and database files had identical SHA-256 checksums. Treat `assets/runtime/` as the reviewable source for these data assets; when preparing a legacy Windows Mobile build, copy its contents into the selected App `bin/<Configuration>/` directory. Future changes to a runtime data file should be made there first and then synchronized into each deployment output layout.

### Rhoda character profile

[`assets/runtime/config/Settings.xml`](assets/runtime/config/Settings.xml) now establishes Rhoda as the default identity: a fox-like conversational companion designed for local, private interaction. [`assets/runtime/personality/rhoda.aeon`](assets/runtime/personality/rhoda.aeon) is the authored character layer loaded with the rest of the personality. It supplies direct replies about her identity, form, current mood, local operation, memory boundary, and quiet presence when alone.

## Embodiment and manufacturing

The [FOX hardware-design archive](embodiment/animals-fox/) is included as a Git submodule. It provides a starting point for a physical, motorised companion—power regulation and dual-motor control—but is an early design archive rather than a production-ready board.

Initialize it after cloning:

```sh
git submodule update --init --recursive
```

Rhoda's AEON runtime is intentionally separate from physical control: it may request high-level companion behaviours, while a dedicated embedded controller must own all safety-critical motor, battery, thermal, and safe-stop decisions. The [embodiment manufacturing path](embodiment/README.md) defines the China-ready iteration gates from design recovery through EVT, DVT, and a traceable pilot build. It also lists the missing artifacts that must exist before a manufacturing order is appropriate.

The [Rhoda development plan](DEVELOPMENT_PLAN.md) organizes the next work across the preserved legacy oracle, a portable console runtime, polyForth/Volatco as a local executive, M6309/INS8040-11 body roles, and the `animals-fox` manufacturing record.

## Assessment notes

The conversational core is substantial and uses a trie-style matcher, XML template/tag handlers, and a configurable AEON knowledge base. The principal technical risks are legacy platform dependence and close coupling between the core, filesystem layout, WinForms UI, and experimental learning code.

Known areas that merit characterization tests before functional changes include:

- synchronous UI work during input, personality loading, and learning;
- the legacy file-encryption helper, which should not be used for new security-sensitive data.
- the static mood and personality-loaded state, which should be instance-based before supporting multiple companions.

The initial Rhoda upgrade fixes the alone-time and persistence calculations, aligns the configured alone-time setting, creates the active user after default predicates load, and exposes the configured mood through Rhoda's conversation profile.

For a modern port, first extract and test the platform-neutral AEON engine and its asset-loading contract, then replace the Compact Framework UI and deployment layers.

## What this codebase may have been—and may still be for

This section is an informed imagination, rather than a claim about the original author's intent. Cartheur.Animals.CF feels like an early seed of the work now expressed through [SMTWAA](https://cartheur.com/pages/smtwaa/) and the [Cartheur Constellation](https://cartheur.com/pages/constellation/): an attempt to make a small machine feel inhabited, local, and close to everyday life. It is not merely a question-answering program, but a conversational creature with a name, accumulated context, a personality library, the capacity to be left alone, and the beginnings of an emotional life.

The connection is unusually direct. AEON is the constellation's machine-intelligence branch: it supplies conversational personality and interaction. SMTWAA supplies the companion question around it—how a soft, animal-inspired presence can use voice, gesture, and familiar cues without pretending to be human; how private, device-centred behaviour can earn trust; and how a companion can remain durable, readable, and repairable. The wider constellation supplies the missing path from an old mobile prototype to a real companion: sovereign local computing, embodied hardware, and disciplined realization.

Its most interesting idea is the meeting of several modest technologies rather than reliance on one opaque “intelligent” mechanism. The AEON files provide authored voice and knowledge; the matcher gives the animal a way to interpret language; predicates and tags give it memory and variation; mood and reinforcement-learning experiments suggest a creature whose internal state might eventually influence what it says and does. This makes the system especially compatible with SMTWAA's preference for clear boundaries and local interaction: its behaviour can be inspected, edited, and discussed rather than simply delegated to a cloud service.

Today, the codebase could be useful as:

- a software-preservation specimen of early mobile conversational-agent design and a living record for the SMTWAA research direction;
- a readable, deterministic alternative to large-language-model chat for studying pattern-based dialogue, authored character, and explainable response paths;
- the conversational layer for an offline, animal-inspired companion built with the constellation's local-compute and embodiment work;
- a test bed for connecting explicit emotional state and reinforcement learning to dialogue behaviour, with every transition inspectable;
- a migration source for a modern companion whose personality remains local, editable, and auditable through AEON data files.

### First character: Rhoda

![Concept art of Rhoda, a small russet-and-cream fox-like artificial companion with stitched soft materials and a warm amber chest light.](assets/rhoda/rhoda-fox-companion-concept.png)

*Rhoda concept study: a soft, local companion designed around warmth, legibility, and quiet presence.*

The first character should be **Rhoda**, the animal already named by this application. She is the right beginning because she is not a blank brand exercise: she gives the new work a concrete continuity point, an existing conversational corpus, and a personality whose behaviour can be preserved and tested before it is expanded.

I imagine Rhoda first as a small fox-like companion: alert rather than demanding, warm without imitating a person, and capable of quiet presence as well as conversation. Her first version should remain deliberately modest—a locally operating character with a clear introduction, a few dependable interaction routines, an inspectable memory boundary, and graceful behaviour when she does not understand. The goal is not to make Rhoda seem omniscient. It is to make her feel trustworthy, particular, and calmly alive.

That is a useful proof of the constellation's full path: AEON keeps her voice legible; SMTWAA keeps the relationship gentle and private; local computing keeps her close to the owner; embodiment gives her a form; and the realization discipline makes her something that can endure. Only after that first character is coherent should a wider animal family—perhaps a bear, rabbit, or other companion—be designed around the same respectful principles.

> A classic reminder of all things human.
