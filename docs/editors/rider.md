# Rider

Open `CSharpProgramming.slnx`. The run configuration of the `Samples` project starts the class that `StartupObject` in `src/Samples.csproj` names.

- Formatting and naming: Rider reads `.editorconfig` while Settings > Editor > Code Style > **Enable EditorConfig support** is on. Rider formats with its own engine, so `dotnet format CSharpProgramming.slnx --verify-no-changes` decides when the two differ.
- Add a sample: add a class file under `src/<Topic>/`, as the [README](../../README.md#add-a-sample) describes.
- IL: Tools > IL Viewer shows the IL of the code under the caret. [IL and machine code](../disassembly.md) covers the command-line targets.
- Profile: see [Windows and Linux](../cross-platform.md) for the .NET diagnostics tools.
