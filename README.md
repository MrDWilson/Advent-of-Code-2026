## Advent of Code Template

This repository is a batteries-included starter for solving Advent of Code in either **.NET 10** or **TypeScript (Bun)**. Both stacks share the same mental model: drop your puzzle inputs in the `Data` folders, inherit from a `SolutionBase`, and call a loader helper (`LoadLines`, `LoadGrid`, etc.) inside `Solve()`. Point the runner at a particular day/part via `appsettings.json` and iterate quickly with either `dotnet run` or `bun run`.

### Repo Usage

The easiest way to utilise this repo would be to make a fork to host yourself, as then you will be able to use source control for your solutions (and share them with others if you choose!).

### Repo Layout

```
├── appsettings.json          # Day/part/run-type selector shared by both runners
├── dotnet/                   # .NET 10 console app
│   ├── Program.cs            # Bootstraps DI + runner
│   ├── Helpers/              # Debug/Extensions utilities
│   ├── Models/               # Grid + SolutionOptions
│   ├── Services/             # FileLoader + SolutionRunner
│   └── Solutions/            # One folder per day (data + solution class)
├── typescript/               # Bun + TypeScript implementation
│   ├── index.ts              # Entry point
│   ├── Helpers/, Models/, Services/ (TS twins of the .NET pieces)
│   └── Solutions/            # Mirrored structure for TS solvers
├── EXAMPLE.md                # Day 1 (2024) puzzle write-up for Day100 example
└── Makefile                  # Convenience commands for build/run in each stack
```

Every day folder (e.g., `dotnet/Solutions/Day07/`) contains:

- `Data/Test1.txt`, `Data/Test2.txt`, `Data/Full1.txt`, `Data/Full2.txt` – drop AoC input here.
- `Day07.cs` or `Day07.ts` – your solver for that part/day.

Day 100 is wired up as an end-to-end example in both languages and described in `EXAMPLE.md`.

### Configuring Which Puzzle to Run

Edit the root `appsettings.json`:

```json
{
  "Solution": {
    "Day": "7",
    "SolutionType": "Second",   // First or Second part
    "RunType": "Full"           // Test uses Test*.txt, Full uses Full*.txt
  }
}
```

The runners read this file to decide which solution class to execute and whether to load the test or full input set.

### Running the .NET Solutions

Prerequisites: .NET 10 SDK.

```bash
# Quick build
make dev-dotnet

# Run the currently selected puzzle
make run-dotnet
# or manually
cd dotnet && dotnet run
```

`Program.cs` discovers every `ISolution` implementation via DI, so adding a new `DayXX` class is enough—no manual registration required. `SolutionRunner` prints which day/part/run-mode is executing and runs either one puzzle (`Run`) or all (`RunAll`).

### Running the TypeScript Solutions

Prerequisites: [Bun](https://bun.sh). The Makefile installs Bun (globally) and project deps for you.

```bash
# Install deps (first run)
make dev-typescript

# Execute the selected puzzle
make run-typescript
# or manually
cd typescript && bun install && bun run index.ts
```

The TypeScript runner mirrors the .NET one: it builds a list of classes implementing `ISolution`, respects the same `appsettings.json`, and outputs answers to stdout.

### Writing a New Solution (.NET)

1. Copy `dotnet/Solutions/DayNN/DayNN.cs` from a previous day or create a new folder.
2. Inherit from `SolutionBase`:

   ```csharp
   public sealed class Day07(IFileLoader loader, IOptions<SolutionOptions> options)
       : SolutionBase(loader, options)
   {
       public override int Day => 7;

       public override async Task<string> Solve()
       {
           var rows = await LoadLines<int>();
           // TODO: solve puzzle
           return result.ToString();
       }
   }
   ```

3. Use the built-in loaders based on the shape you need:
   - `LoadRaw<T>()` – entire file as a single value.
   - `LoadLines<T>()` – typed lines.
   - `LoadGrid<T>()` – 2D grid helper (`Grid<T>` has `Get`, `FindConnectedRegion`, etc.).
   - `LoadItems<T>()` – splits each line on whitespace into typed tuples.

`CurrentOptions` exposes the active `SolutionOptions`, so you can branch on `SolutionType` for part 1 vs 2 without re-reading config.

### Writing a New Solution (TypeScript)

1. Create `typescript/Solutions/DayNN/DayNN.ts`.
2. Extend the `SolutionBase` class:

   ```ts
   import { SolutionBase, type SolutionDependencies } from "../SolutionBase.ts";

   class Day07 extends SolutionBase {
     public readonly day = 7;

     public constructor(deps: SolutionDependencies) {
       super(deps);
     }

     public async solve(): Promise<string> {
       const rows = await this.loadLines<number>();
       // TODO: solve puzzle
       return result.toString();
     }
   }
   ```

3. Available helpers mirror the .NET versions:
   - `loadRaw()` returns the raw file contents.
   - `loadLines<T>()`, `loadGrid<T>()`, `loadItems<T>()` return typed structures.
   - `this.options` exposes `day`, `solutionType`, and `runType`.

Registering the class is automatic—just export it from its file.

### Logging & Utilities

- **Debug helpers:** `dotnet/Helpers/Debug.cs` (`Debug.WriteLine`, `Debug.WriteLine(IEnumerable<IEnumerable<T>>)`), and `typescript/Helpers/Debug.ts` (`Debug.writeLine`, `Debug.writeNested`) make it easy to dump arrays or matrices while iterating on solutions.
- **Grid model:** both languages ship a `Grid<T>` with convenience methods (`get`, `findItems`, `findConnectedRegion`, `calculateRegionPerimeter`, etc.) for 2D puzzles.
- **Extensions (C#) / helpers (TS):** common utility functions live under `Helpers/Extensions.*` if you need grouped iteration patterns.

### Example Puzzle (Day 100)

The `Day100` folder in each language shows a complete implementation for 2024 Day 1, including data files (`Test*.txt`, `Full*.txt`) and narrative (`EXAMPLE.md`). Use it as a reference when onboarding new folks.

### Suggested Workflow

1. Update `appsettings.json` to point at the day/part you’re tackling.
2. Drop AoC inputs into the corresponding `Data` files (use `Test` for sample inputs, `Full` for your full dataset).
3. Implement/modify the solver in `.cs` and/or `.ts`.
4. Run via `make run-dotnet` or `make run-typescript`.
5. Use the Debug helpers to inspect data structures or intermediate states.

### Language Requirements

The templates have been implemented using .NET 10 and Bun, but these are not hard requirements. The .NET version can be changed in the .csproj, and another package manager for Node can be used if desired.

Happy coding!
