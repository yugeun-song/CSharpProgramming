# CSharpProgramming

C# samples organized by topic. They build and run the same way on Windows and Linux, in Visual Studio 2026, JetBrains Rider and Neovim. Visual Studio and Rider debug them.

## Layout

| Path | Contents |
|---|---|
| `src/<Topic>/<Sample>.cs` | one sample per file: a static class with its own `Main` method |
| `src/Samples.csproj` | the project that builds every sample; `StartupObject` picks the one that starts |
| `CSharpProgramming.slnx` | the solution |
| `Directory.Build.props`, `Directory.Build.targets` | shared settings: `net10.0`, nullable reference types, code style on build, output per host OS |
| `.editorconfig` | Microsoft C# conventions for formatting and naming |
| `eng/Disassembly.*` | targets that write IL and machine code |
| `dotnet-tools.json` | pinned .NET diagnostics tools |
| `.vsconfig`, `settings.VisualStudio.json`, `.lazy.lua` | Visual Studio components and debugger options, and Neovim settings for this repository |

Topic directories appear with their first sample. Build output goes to `artifacts/<windows|linux|osx>/`.

## Build and run

```sh
dotnet run src/<Topic>/<Sample>.cs
dotnet run --project src -p:StartupObject=Samples.<Topic>.<Sample>
dotnet build CSharpProgramming.slnx
dotnet format CSharpProgramming.slnx --verify-no-changes
```

The first command builds one file on its own. The second builds every sample and starts the one that `StartupObject` names.

## Add a sample

Create `src/<Topic>/<Sample>.cs` with the namespace `Samples.<Topic>` and a static class `<Sample>` that has a `Main` method. The project picks up the file by itself. A sample that uses types from other files runs only through the project.

## Guides

- [Coding style](docs/coding-style.md)
- [IL and machine code](docs/disassembly.md)
- [Windows and Linux](docs/cross-platform.md): debugging and profiling across the two systems
- Editors: [Visual Studio 2026](docs/editors/visual-studio.md), [Rider](docs/editors/rider.md), [Neovim](docs/editors/neovim.md)

## License

[0BSD](LICENSE)
