[🇺🇸 English](README.md)

# FanControl.OmenPlugin

[FanControl](https://github.com/Rem0o/FanControl.Releases) 的 **HP Omen** 笔记本风扇控制插件。无需依赖 OMEN Gaming Hub，即可通过 HP Omen BIOS WMI 接口 (`root\wmi\hpqBIntM`) 实现完整的风扇控制。

## ⚠️ 硬件兼容性说明
- **测试环境**：本项目基于 **HP Omen 10 (16.1寸)** 开发测试。**不确定是否适配所有 HP Omen 硬件**。
- **关键发现**：在该设备上，如果不查询**风扇数量**（指令 0x10），则**无法持续控制**风扇转速。因此代码在每次设置转速前都会执行一次读取操作。

## ❓ 为什么要做这个插件？
因为 **我遇到** OMEN Gaming Hub 在我的电脑上莫名占用大量显存（VRAM），并且内存和 CPU 的使用率异常高。开发此插件正是为了彻底摆脱对它的依赖，在保留完整风扇控制能力的同时，大幅降低系统资源的开销。

## 🙏 参考项目

本项目在开发过程中使用了以下 AI 工具辅助：

- **[opencode](https://opencode.ai)** - 用于软件工程任务的交互式 CLI 工具
- **Qwen 3.6 Plus** - 用于代码生成和审查的 AI 模型

本项目在开发过程中参考了以下项目的代码或线索：

1. **开发参考**: 最初通过 **[fanControl (Giacomix02)](https://github.com/Giacomix02/fanControl)** 了解到 OmenHwCtl，从而得以完成本插件。
2. **核心逻辑**: BIOS WMI 通信逻辑参考 **[OmenHwCtl](https://github.com/GeographicCone/OmenHwCtl)**。
3. **代码结构**: 插件标准实现参考 **[FanControl.DellPlugin](https://github.com/Rem0o/FanControl.DellPlugin)**。

## ✨ 特性

- **完整硬件监控**：支持读取风扇数量、实时转速和 CPU 温度。
- **精确映射逻辑**：将插件面板输入的 `0-100%` 平滑映射到 BIOS 指令范围 `0-64`（对应约 0 - 6400 RPM）。
- **高稳定性设计**：
  - **启动自动唤醒**：内置重试机制，解决 Windows 启动早期 WMI 驱动加载延迟导致插件失效的问题。
  - **防心跳机制 (0x10)**：基于上述硬件特性的防抢占保护，通过模拟读取指令维持手动控制通道活跃。
- **无外部依赖**：安装后完全独立运行，无需保留任何 Python 或 PowerShell 脚本环境。

## 📦 安装

**前置要求：**
你必须先下载并安装 [FanControl](https://github.com/Rem0o/FanControl.Releases) 软件。

**方法一：软件内自动安装（推荐）**
1. 打开 FanControl。
2. 进入 **设置** (齿轮图标) -> **插件 (Plugins)**。
3. 点击 **安装插件 (Install plugin)**，在弹出的窗口中选择下载好的 `FanControl.OmenPlugin.dll` 即可。

**方法二：手动安装**
1. 下载 `FanControl.OmenPlugin.dll`。
2. 在 FanControl 安装目录下的 `Plugins` 文件夹中，创建一个名为 `OmenPlugin` 的子文件夹。
   - 完整路径通常为：`FanControl安装目录\Plugins\OmenPlugin\`
3. 将 DLL 文件复制到上述文件夹中。
4. 重启 FanControl 软件。

## 🛠️ 编译指南

### 环境要求
- .NET Framework 4.8 SDK
- MSBuild (安装 Visual Studio 或 Build Tools)

### 编译步骤

**方法一：Developer Command Prompt (推荐)**
```cmd
cd <项目路径>
msbuild FanControl.OmenPlugin.csproj -p:Configuration=Release -t:Rebuild
```

**方法二：Visual Studio**
打开 `.csproj` 项目文件，将配置改为 `Release`，执行“重新生成”。

## 💡 原理说明

- **设置指令 (0x2E)**：通过发送两个字节分别控制 CPU 和 GPU 风扇的目标转速等级。
- **防抢占机制 (0x10)**：HP BIOS 在无操作时会自动收回控制权。本插件在每次调整转速前，会先执行一次“读取风扇数量”作为心跳包，从而维持手动控制通道的权限（这对于本设备至关重要）。
- **数值换算**：
  ```text
  目标等级 = (输入百分比 / 100) * 64
  例如：50% 输入 = 32 级 (约 3200 RPM)
  ```

## 🐛 常见问题

- **插件无法工作？**
  尝试关闭 OMEN Gaming Hub，防止软件后台争抢控制权。

## 🔧 开启调试日志

默认情况下日志处于关闭状态。如需调试，请在 `OmenPlugin.cs` 中找到 `Log(string msg)` 方法并取消注释写入逻辑：
```csharp
internal static void Log(string msg)
{
    // 取消注释下行以开启日志：
    // System.IO.File.AppendAllText(LogFile, $"[{DateTime.Now}] {msg}\n");
}
```
