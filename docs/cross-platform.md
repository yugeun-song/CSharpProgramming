# Windows and Linux

The samples target `net10.0`. On Windows, Visual Studio installs the .NET SDK. On Linux, the distribution package provides it. `global.json` accepts any SDK from 10.0.100 on, including later major versions.

## One working tree, two hosts

Build output goes to `artifacts/windows/` or `artifacts/linux/`. Visual Studio on Windows and `dotnet` in WSL can therefore build the same checkout without overwriting each other's restore and build state. WSL builds a checkout under `/mnt/c` more slowly than a clone inside the distribution.

## Run and debug on Linux from Windows

- Visual Studio: select the **WSL** launch profile in the debug target list. `src/Properties/launchSettings.json` holds the profile. Visual Studio builds on Windows and runs the build output with `dotnet` in the default WSL distribution, which needs the .NET 10 runtime. `.vsconfig` asks for the ".NET Debugging with WSL" component that this needs.
- To debug a process that already runs in WSL, start it with `dotnet run` and choose Debug > Attach to Process with the connection type **Windows Subsystem for Linux (WSL)**. Use this for samples that read from standard input.

## Profiling

| Tool | Windows | Linux |
|---|---|---|
| Visual Studio: Debug > Performance Profiler | yes | opens traces collected on Linux |
| `dotnet-trace`, `dotnet-counters`, `dotnet-gcdump`, `dotnet-dump` | yes | yes |

Run `dotnet tool restore` once to get the diagnostics tools that `dotnet-tools.json` pins. For example:

```sh
dotnet trace collect -- dotnet artifacts/linux/bin/Samples/release/Samples.dll
```

Visual Studio and PerfView on Windows open `.nettrace` and `.gcdump` files that you collect on Linux.
