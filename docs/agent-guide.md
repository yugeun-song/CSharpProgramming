# CSharpProgramming

C# study samples organized by topic. Each sample is a console project in `src/<Topic>/<Topic>.<Sample>/`, and `CSharpProgramming.slnx` lists every sample.

- `README.md` maps the layout and the commands. The guides in `docs/` cover the coding style, IL and machine code, work across Windows and Linux, and each editor.
- The C# sources follow `docs/coding-style.md`, which `.editorconfig` encodes. `dotnet format CSharpProgramming.slnx --verify-no-changes` checks formatting and naming.
- Shared settings live in `Directory.Build.props`. A sample project sets only what differs, normally `OutputType`. Create samples from `eng/templates/StudySample`, add them with `dotnet sln add`, and give each a `README.md` with its notes.
- Text files use LF. `.gitattributes` keeps CRLF only for `.bat` and `.cmd`.
- Build output goes to `artifacts/<host OS>/`, so Windows and WSL can build the same working tree.
