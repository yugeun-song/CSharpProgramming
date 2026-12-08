# Rider

Open `CSharpProgramming.slnx`. Rider creates a run configuration for each sample project.

- Formatting and naming: Rider reads `.editorconfig` while Settings > Editor > Code Style > **Enable EditorConfig support** is on. Rider formats with its own engine, so `dotnet format CSharpProgramming.slnx --verify-no-changes` decides when the two differ.
- Add a sample: right-click the solution > Add > New Project and pick **Study sample (CSharpProgramming)**. Run `dotnet new install eng/templates/StudySample` once so that the template appears.
- IL: Tools > IL Viewer shows the IL and lowered C# of the code under the caret. [IL and machine code](../disassembly.md) covers the command-line targets.
- Profile: Rider bundles dotTrace and dotMemory. See [Windows and Linux](../cross-platform.md) for the .NET diagnostics tools.
