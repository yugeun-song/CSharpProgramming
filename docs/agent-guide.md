# CSharpProgramming

C# samples organized by topic. Each sample is one file, `src/<Topic>/<Sample>.cs`, with a static class that has its own `Main` method. `src/Samples.csproj` builds every sample, and its `StartupObject` picks the one that starts. `dotnet run src/<Topic>/<Sample>.cs` builds and runs one file on its own.

- `README.md` maps the layout and the commands. The guides in `docs/` cover the coding style, IL and machine code, work across Windows and Linux, and each editor.
- The C# sources follow `docs/coding-style.md`, which `.editorconfig` encodes. `dotnet format CSharpProgramming.slnx --verify-no-changes` checks formatting and naming.
- Shared settings live in `Directory.Build.props`. They apply to the project and to a single file built on its own.
- Text files use LF. `.gitattributes` keeps CRLF only for `.bat` and `.cmd`.
- Build output goes to `artifacts/<host OS>/`, so Windows and WSL can build the same working tree.
