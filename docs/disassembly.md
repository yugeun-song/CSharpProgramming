# IL and machine code

The C# compiler turns source into IL. At run time the JIT compiles IL into machine code for the current CPU and operating system. ReadyToRun compiles the same IL ahead of time for a chosen target. The commands below show each stage.

## IL and lowered C#

```sh
dotnet build src/<Topic>/<Topic>.<Sample> -t:Il [-c Release]
```

The `Il` target writes two files to `artifacts/<host>/disasm/<Project>/<configuration>/`:

- `<Project>.il`: the IL of every method.
- `<Project>.decompiled.cs`: the assembly decompiled as C# 1.0. It shows how the compiler lowers `foreach`, lambdas, iterators, `async` and pattern matching.

The target runs ILSpy's `ilspycmd` through `dotnet tool exec`. `ILSpyCmdVersion` in `eng/Disassembly.targets` pins its version.

## Machine code from the JIT on this machine

```sh
dotnet run --project src/<Topic>/<Topic>.<Sample> -c Release -e DOTNET_JitDisasm=Max
```

`DOTNET_JitDisasm` takes method names, `Type:Method` pairs or `*` wildcards, separated by spaces. Each listing names the tier that produced it.

| Option | Effect |
|---|---|
| `-e DOTNET_TieredCompilation=0` | compile optimized code at the first call instead of Tier0 code first |
| `-e DOTNET_JitDisasmSummary=1` | list every method that the JIT compiles, with its tier |
| `-e DOTNET_JitStdOutFile=<file>` | write the listings to a file |
| `-e DOTNET_ReadyToRun=0` | ignore precompiled framework code, so the JIT compiles it too |

## Machine code for other systems and CPUs

```sh
dotnet build src/<Topic>/<Topic>.<Sample> -t:Asm -p:JitDisasm=Max
```

The `Asm` target compiles the Release build with crossgen2, the ReadyToRun compiler, once for each runtime identifier in `AsmRuntimeIdentifiers`. It writes `artifacts/<host>/disasm/<Project>/<rid>.asm`. The default list is `win-x64;win-arm64;linux-x64;linux-arm64`; set another with `-p:AsmRuntimeIdentifiers="linux-x64;osx-arm64"`. The first run downloads a runtime pack for each identifier.

- `win-x64` and `linux-x64` share the instruction set but not the calling convention. Windows passes the first integer arguments in `rcx`, `rdx`, `r8` and `r9`. Linux follows the System V ABI: `rdi`, `rsi`, `rdx`, `rcx`, `r8` and `r9`.
- `linux-arm64` passes arguments in `x0` to `x7` (`w0` to `w7` for 32-bit values) and uses Arm64 instructions such as `csel` for a conditional move.
- ReadyToRun code comes from the same RyuJIT compiler, but it must stay valid when the framework is updated. It cannot treat `static readonly` values as constants, and calls outside the assembly go through indirection cells. Tier1 code from the JIT can therefore differ. A method that ReadyToRun cannot precompile has no listing.

## In the editors

- Visual Studio: Debug > Windows > Disassembly while the debugger is stopped. See [Visual Studio 2026](editors/visual-studio.md) for the options that show optimized code.
- Rider: Tools > IL Viewer shows the IL and lowered C# of the code under the caret.
