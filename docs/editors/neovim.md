# Neovim

Neovim applies `.editorconfig` by itself. LazyVim's `lang.dotnet` extra (`:LazyExtras`) adds the C# language features: OmniSharp, netcoredbg and the csharpier formatter.

lazy.nvim loads `.lazy.lua` from the repository after it asks you to trust the file. Start Neovim inside the repository so that it finds the file. `.lazy.lua` changes two things for this repository:

- C# formatting goes through the language server instead of csharpier, so `.editorconfig` decides the result, as in Visual Studio and `dotnet format`.
- The debug configuration **Build and launch the project of this file** builds the project that contains the current buffer and starts its output under netcoredbg.

Commands from a buffer in a sample's directory, where `%:h` expands to that directory:

```vim
:!dotnet format CSharpProgramming.slnx --verify-no-changes
:!dotnet build %:h -t:Il
:!dotnet build %:h -t:Asm -p:JitDisasm=Max
```

[IL and machine code](../disassembly.md) explains the `Il` and `Asm` targets.
