# Visual Studio 2026

Open `CSharpProgramming.slnx`. When a component that `.vsconfig` lists is missing, Visual Studio offers to install it.

`settings.VisualStudio.json` sets debugger options for this solution and overrides the user's own settings. It clears **Enable Just My Code**, **Suppress JIT optimization on module load** and **Automatically deoptimize debugged functions**, so the Disassembly window shows the optimized code of a Release build.

## Work

- Choose the sample: right-click the **Samples** project > **Properties**.

  ![The context menu of the Samples project in Solution Explorer, with Properties marked](media/visual-studio-project-properties-menu.png)

  On Application > General, **Startup object** lists every class with a `Main` method. Visual Studio writes the choice to `src/Samples.csproj` and starts that class on F5.

  ![The Application page of the Samples project's properties, with the Startup object list marked](media/visual-studio-startup-object.png)
- Add a sample: add a class file under `src\<Topic>\`, as the [README](../../README.md#add-a-sample) describes.
- Visual Studio cannot start a `.cs` file on its own. It opens such a file as a miscellaneous file, outside any project.
- Run on Linux: select the **WSL** launch profile. See [Windows and Linux](../cross-platform.md). The Disassembly window does not work there; use `DOTNET_JitDisasm` from [IL and machine code](../disassembly.md).
- Machine code: Debug > Windows > Disassembly while the debugger is stopped.
- Profile: Debug > Performance Profiler.
- Code cleanup on save is a per-user setting: Tools > Options > Text Editor > Code Cleanup.
- Terminal commands, such as the `Il` and `Asm` targets in [IL and machine code](../disassembly.md), run in View > Terminal.
