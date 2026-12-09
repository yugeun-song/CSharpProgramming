# Neovim

Neovim applies `.editorconfig` by itself. For the C# language features, use Microsoft's Roslyn language server, the server of Visual Studio Code's C# extension (nvim-lspconfig's `roslyn_ls`). It opens `CSharpProgramming.slnx` and takes formatting and code style from `.editorconfig`, as Visual Studio and `dotnet format` do. Its restore and design-time builds write to `artifacts/linux/` in WSL, apart from Visual Studio's `artifacts/windows/`.

lazy.nvim loads `.lazy.lua` from the repository after it asks you to trust the file. Start Neovim inside the repository so that it finds the file. `.lazy.lua` keeps C# formatting on the language server when a formatter such as csharpier is configured, so `.editorconfig` decides the result.

Microsoft's .NET debugger is licensed only for Microsoft's IDEs, so Neovim cannot use it. Debug a sample in Visual Studio, which can run it in WSL as [Windows and Linux](../cross-platform.md) describes, or in [Rider](rider.md), which debugs on Linux too.

Commands from a sample's buffer, where `%` expands to its file:

```vim
:!dotnet run %
:!dotnet format CSharpProgramming.slnx --verify-no-changes
:!dotnet build % -t:Il
:!dotnet build % -t:Asm -p:JitDisasm=Max
```

[IL and machine code](../disassembly.md) explains the `Il` and `Asm` targets.
