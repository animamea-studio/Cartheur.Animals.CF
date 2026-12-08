# Cartheur.Animals.CF

Cartheur.Animals.CF is a legacy emotional virtual-pet prototype for Windows Mobile 6 Standard. It provides a text-based conversational animal whose responses are driven by an AEON personality knowledge base, conversation context, and a developing mood model.

The solution is organized into three projects:

- `Cartheur.Animals.CF` — the .NET Compact Framework core: AEON parsing and response generation, text normalization, personality and mood logic, and reinforcement-learning experiments.
- `Cartheur.Animals.CF.Gui` — the Windows Forms interface for interacting with the animal and inspecting responses.
- `Cartheur.Animals.CF.App` — the Windows Mobile application entry point.

The project targets .NET Compact Framework 3.5 and the Windows Mobile 6 Standard SDK. Its personality, configuration, maps, and supporting knowledge are stored in the bundled `.aeon`, XML, and data files.

> A classic reminder of all things human.
