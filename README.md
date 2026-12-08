# CSharpProgramming

C# study samples organized by topic. They build, run and debug the same way on Windows and Linux, in Visual Studio 2026, JetBrains Rider and Neovim.

## Layout

| Path | Contents |
|---|---|
| `src/<Topic>/<Topic>.<Sample>/` | one console project per sample, with its notes in `README.md` |
| `CSharpProgramming.slnx` | the solution that lists every sample |
| `Directory.Build.props`, `Directory.Build.targets` | shared settings: `net10.0`, nullable reference types, code style on build, output per host OS |
| `.editorconfig` | Microsoft C# conventions for formatting and naming |
| `eng/Disassembly.*` | targets that write IL, lowered C# and machine code |
| `eng/templates/StudySample/` | the template for a new sample |
| `dotnet-tools.json` | pinned .NET diagnostics tools |
| `.vsconfig`, `.lazy.lua` | Visual Studio components and Neovim settings for this repository |

Topic directories appear with their first sample. Build output goes to `artifacts/<windows|linux|osx>/`.

## Build and run

```sh
dotnet build CSharpProgramming.slnx
dotnet run --project src/<Topic>/<Topic>.<Sample>
dotnet format CSharpProgramming.slnx --verify-no-changes
```

## Add a sample

```sh
dotnet new install eng/templates/StudySample
dotnet new study-sample -n <Topic>.<Sample> -o src/<Topic>/<Topic>.<Sample>
dotnet sln add src/<Topic>/<Topic>.<Sample>
```

After the install, Visual Studio and Rider also list **Study sample (CSharpProgramming)** in their new-project dialogs.

## Guides

- [Coding style](docs/coding-style.md)
- [IL and machine code](docs/disassembly.md)
- [Windows and Linux](docs/cross-platform.md): debugging and profiling across the two systems
- Editors: [Visual Studio 2026](docs/editors/visual-studio.md), [Rider](docs/editors/rider.md), [Neovim](docs/editors/neovim.md)

## License

[0BSD](LICENSE)
