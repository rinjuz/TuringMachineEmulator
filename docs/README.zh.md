[English](../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · **简体中文** · [日本語](README.ja.md)

# 图灵机模拟器

这款 Windows 桌面应用使用 C#、WinUI 3 和 .NET 10 开发。你可以跟踪读写头在双向纸带上的移动，查看当前转移规则，也可以回退一步，对比执行前后的变化。

![加一 · 深色](screenshots/zh-increment.png)

## 运行第一个程序

1. 从发布目录启动 `TuringMachineEmulator.exe`，或按下方说明从源码构建。
2. 选择 **示例** → **加一**。打开纸带后，机器回到第 0 步，状态为 q0。点击 **重置** 查看初始输入 `1011`。
3. 点击 **单步** 或 **运行**。读写头找到数字的右端，然后向左进位。最终结果 `1100` 对应十进制的 12。点击 **后退** 可恢复上一步之前的纸带内容、读写头位置和状态。

滑块可将速度调至每秒 0.5 到 32 次转移。点击 **+** 打开一台新机器。每个标签页都有独立的纸带、规则、速度和历史记录。切换标签页后，其他机器仍会在后台运行。

## 示例

每个示例都包含一个 UTF-8 编码的纸带文件和一个可编辑的转移规则文件。

| 示例 | 输入 | 结果 | 文件 |
| --- | --- | --- | --- |
| 加一 | `1011` | `1100` | [纸带](../Examples/01-Increment.txt) · [规则](../Examples/01-Increment.tm) |
| 按位取反 | `01101` | `10010` | [纸带](../Examples/02-Invert.txt) · [规则](../Examples/02-Invert.tm) |
| 一元加法 | `111+11` | `11111` | [纸带](../Examples/03-Unary.txt) · [规则](../Examples/03-Unary.tm) |
| 扩展一位 | `111` | `1000` | [纸带](../Examples/04-Overflow.txt) · [规则](../Examples/04-Overflow.tm) |
| 二进制计数器 | `00000000` | `11111111` | [纸带](../Examples/05-Counter.txt) · [规则](../Examples/05-Counter.tm) |

将同名的 .txt 和 .tm 文件放入 Examples 文件夹并重启应用。可在同名的 [.titles](../Examples/01-Increment.titles) 文件中设置标题，每行一种语言（zh=我的示例）。 点击齿轮旁的 **?** 可在单独的窗口中打开帮助。

表格省略了两端的空白格。计数器依次经过一个字节的全部 256 个值，在 `FF` 处停止，不会回到零。每次递增可能需要多次转移。在 `add0` 状态下读取当前完整数值，在 `HALT` 状态下读取最终结果。

![二进制计数器 · FF · 浅色](screenshots/zh-counter.png)

## 编写自己的程序

在同一目录下创建两个主文件名相同、扩展名不同的文件。点击 **打开纸带…** 并选择 `.txt` 文件，模拟器会一并加载同名的 `.tm` 文件。如果找不到规则文件，则沿用当前标签页的程序。

### 纸带文件

将以下三行保存为 `flip.txt`，表示三个格子 `101`。

```text
1
0
1
```

每行包含一个 Unicode 符号。空行或 `_` 表示空白格。空白字符和 `#` 是保留字符。读写头从第 0 格开始，纸带可以向左右两侧延伸。

### 转移规则文件

将以下程序保存为 `flip.tm`。它会把 `101` 变成 `010`。

```text
q0 0 1 R q0    # 将零变为一
q0 1 0 R q0    # 将一变为零
q0 _ _ S HALT  # 遇到第一个空白格时停止
```

每条规则有五个用空格分隔的字段，依次为当前状态、读取符号、写入符号、移动方向和下一状态。可以在 `#` 后添加注释。初始状态是 `q0`，终止状态是 `HALT`。写入 `_` 会清空当前格。`L` 表示左移，`R` 表示右移，`S` 表示原地不动。

每个状态与读取符号的组合最多对应一条规则。找不到规则时，模拟器会停止并说明原因。点击 **打开 .tm** 加载其他程序，或点击 **编辑** 修改规则。应用修改会重置纸带并清除步骤历史。

## 保存结果

模拟器使用副本，原始示例保持不变。选择 **内存中** 时，请在关闭标签页前点击 **另存为…**。选择 **文件中** 时，每次执行、撤销或重置都会更新单独的工作副本。文件路径显示在当前标签页中。

**另存为…** 只导出纸带。第一行对应最左侧有记录的格子。导出的文件不包含程序、读写头位置或执行历史。

## 设置

点击标题旁的齿轮图标，选择 **语言**。默认选项 **跟随 Windows** 使用 Windows 显示语言。如果该语言不受支持，则使用英语。更改会保存并应用于所有标签页，机器不会重置。八种语言的翻译文件位于 [Locales](../Locales)。

在 **主题** 中可以选择 **跟随 Windows**、**浅色** 或 **深色**。默认情况下，应用会实时跟随 Windows 主题。手动选择的主题在重启后仍然有效。

## 构建与运行

在 Windows 上安装支持 .NET 10 的 SDK、面向 10.0.26100.0 的 Windows SDK 和 WinUI 开发工具。在 Visual Studio 中打开 [TuringMachineEmulator.slnx](../TuringMachineEmulator.slnx)，选择 **x64** 并运行项目。

在项目目录下使用 PowerShell 执行以下命令，发布包含运行时的 x64 版本。

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

分发时请复制整个 `Publish` 文件夹，包括运行库、资源和示例。

### 运行测试

```powershell
dotnet run --project .\Checks\Checks.csproj
```

测试涵盖示例程序、撤销、纸带导出、机器独立性、无效规则、语言选择和示例注释翻译。
