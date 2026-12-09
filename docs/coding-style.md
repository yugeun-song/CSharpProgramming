# Coding style

The C# sources follow Microsoft's [C# coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) and [identifier naming rules](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/identifier-names). `.editorconfig` encodes them for Visual Studio, Rider, the C# language server in Neovim and `dotnet format`.

## Names

| Symbol | Style | Example |
|---|---|---|
| namespace, type, method, property, event, local function | PascalCase | `CodeGeneration`, `Max` |
| interface | `I` + PascalCase | `IShape` |
| type parameter | `T` + PascalCase | `TItem` |
| constant field or local | PascalCase | `MaxCount` |
| private or internal field | `_` + camelCase | `_value` |
| private or internal static field | `s_` + camelCase | `s_cache` |
| thread-static field | `t_` + camelCase | `t_buffer` |
| parameter, local variable | camelCase | `inputValue` |

A sample file `src/<Topic>/<Sample>.cs` holds the static class `<Sample>` in the namespace `Samples.<Topic>`, so the namespace follows the directory. Topic names follow Microsoft's repositories: plural for a group of countable things, as `Strings` and `Expressions` (dotnet/docs `strings`, `expressions`; dotnet/runtime `Collections`), and singular for an area or an uncountable concept (dotnet/runtime `Text`, `Threading`). A sample's class, and so its file, is singular. A source file is named after the type that it holds. Infrastructure directories (`src`, `eng`, `docs`, `artifacts`) are lowercase, as in dotnet/runtime.

## Enforcement

- The build reports these as warnings: formatting (IDE0055), unnecessary `using` directives (IDE0005), `using` placement (IDE0065), file-scoped namespaces (IDE0161), modifier order (IDE0036) and naming (IDE1006).
- `var`, `new()`, collection expressions and initializers stay suggestions, because a sample sometimes shows the older form on purpose.
- `dotnet format CSharpProgramming.slnx` applies the fixes, and `--verify-no-changes` only checks. It also replaces framework type names such as `String` with keywords (IDE0049). It applies code fixes after the whitespace pass, so after a large fix a second run can still change line endings.
- Naming has no automatic fix. `.editorconfig` cannot select `[ThreadStatic]` fields, so suppress IDE1006 on a `t_` field.
- The 65-character line limit in the conventions applies to code shown on docs pages, not to this repository.

## Differences from the dotnet/docs `.editorconfig`

The conventions page suggests the [dotnet/docs `.editorconfig`](https://github.com/dotnet/docs/blob/a9d609595f9b72ac1acd8c60170b92ae3c0644bf/.editorconfig) as a starting point. This repository differs in three settings:

- `charset = utf-8` without a byte order mark, because Linux tools and script shebang lines do not expect one.
- `end_of_line = lf` for every file except `.bat` and `.cmd`.
- A local states its type by default, and the editor suggests the explicit type in place of `var`. The conventions use `var` when the type is apparent from the right side.
