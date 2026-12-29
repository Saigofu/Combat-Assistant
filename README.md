# Combat Assistant - Auto Block and Perfect Dodge

A standalone combat helper for Phantom Blade Zero. It runs as a single
executable with a small window where you turn features on or off while the game
is running. No installation, no mod manager, and no files placed inside the game
folder.

## Features

- **Auto Block** - blocks and lands perfect parries automatically.
- **Auto Perfect Dodge** - dodges at the perfect moment before a hit lands.
- **Auto Dodge** - also dodges ordinary attacks. Turn it off to dodge those
  yourself while keeping the perfect dodge.

Each feature has its own switch. Close the window or turn everything off to stop
the assistance.

## How it works

The project has two parts:

- `panel/` - the window and launcher, written in C# and compiled to a native
  executable with .NET NativeAOT. It detects the running game process, talks to
  the in-game component through a shared memory block, and shows the status.
- `payload/` - a small freestanding C++ library loaded into the game. It finds
  the relevant game routines by signature, applies the combat patches on the
  game thread, and restores them when the features are turned off or the window
  is closed.

## Build

The release executable is built on Windows with .NET NativeAOT.

Requirements:

- .NET SDK 8.0 or newer
- LLVM 18 or newer (`clang`, `lld-link`, `llvm-dlltool`, `llvm-rc`) on PATH
- The MSVC toolchain (Visual Studio 2022 "Desktop development with C++"),
  required by NativeAOT

Then run:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

This produces `CombatAssistant.exe` in the repository root.

Every push to `main` and every tag also builds the executable automatically on
GitHub Actions (see `.github/workflows/build.yml`), and the result can be
downloaded from the run's artifacts.

## License

MIT. See `LICENSE`.
