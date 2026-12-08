# Visual Studio 2026

Open `CSharpProgramming.slnx`. When a component that `.vsconfig` lists is missing, Visual Studio offers to install it.

## Settings outside the repository

Visual Studio keeps these settings per user, so set them once:

- Right-click the solution > Configure Startup Projects > **Current selection**. F5 then starts the project of the active document, so every sample is its own entry point.
- Tools > Options > Debugging > General: clear **Enable Just My Code** and **Suppress JIT optimization on module load**. The Disassembly window then shows the optimized code of a Release build.
- Tools > Options > Text Editor > Code Cleanup: choose whether to run a cleanup profile on save.

## Work

- Add a sample: right-click the topic's solution folder > Add > New Project > **Study sample (CSharpProgramming)**. Set the location to `src\<Topic>\` and the name to `<Topic>.<Sample>`. Run `dotnet new install eng/templates/StudySample` once so that the template appears.
- Run on Linux: select the **WSL** launch profile. See [Windows and Linux](../cross-platform.md).
- Machine code: Debug > Windows > Disassembly while the debugger is stopped.
- Profile: Debug > Performance Profiler.
- Terminal commands, such as the `Il` and `Asm` targets in [IL and machine code](../disassembly.md), run in View > Terminal.
