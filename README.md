[🇨🇳 中文说明](README_zh.md)

# FanControl.OmenPlugin

A plugin for [FanControl](https://github.com/Rem0o/FanControl.Releases) that enables full fan control for HP Omen laptops. It bypasses OMEN Gaming Hub by interacting directly with the HP Omen BIOS WMI interface (`root\wmi\hpqBIntM`).

## ⚠️ Hardware Compatibility
- **Tested Environment**: Developed and tested on **HP Omen 10 (16.1-inch)**. Compatibility with all other HP Omen hardware is **not guaranteed**.
- **Critical Requirement**: On this hardware, it is **impossible to maintain persistent fan control** without querying the fan count (Command 0x10). The plugin executes a synchronous query before every control command to ensure the connection remains active.

## ❓ Why this plugin?

I created this because **OMEN Gaming Hub** was consuming an unusual amount of VRAM, Memory, and CPU on my machine. This plugin allows me to completely replace it, significantly reducing background resource overhead while retaining precise, automatic fan control.

## 🙏 Acknowledgements

This project was developed with the assistance of AI tools:

- **[opencode](https://opencode.ai)** - Interactive CLI tool for software engineering tasks
- **Qwen 3.6 Plus** - AI model for code generation and review

This project was developed with reference to the following projects:

1. **Development Reference**: Found the underlying OmenHwCtl project via **[fanControl (Giacomix02)](https://github.com/Giacomix02/fanControl)**.
2. **Core Reference**: BIOS WMI logic based on **[OmenHwCtl](https://github.com/GeographicCone/OmenHwCtl)**.
3. **Structure**: Plugin code structure based on **[FanControl.DellPlugin](https://github.com/Rem0o/FanControl.DellPlugin)**.

## ✨ Features

- **Full Hardware Telemetry**: Retrieves fan count, real-time fan RPM, and CPU temperature.
- **Precise Mapping**: Maps the `0-100%` input range to `0-64` BIOS levels (approx. 0 - 6400 RPM).
- **High Stability**:
  - **Auto-Wake**: Built-in retry logic on initialization to handle WMI service delays during Windows startup.
  - **Anti-Hijack Heartbeat (0x10)**: Mandatory status query before every fan update to prevent the BIOS from reverting control back to automatic mode (specific to this hardware).
- **Zero Dependencies**: Runs completely standalone. No external scripts or environments required after installation.

## 📦 Installation

**Prerequisites:**
You must have [FanControl](https://github.com/Rem0o/FanControl.Releases) installed.

**Method 1: Automatic (Recommended)**
1. Open FanControl.
2. Navigate to **Settings** (gear icon) > **Plugins**.
3. Click **Install plugin** and select `FanControl.OmenPlugin.dll`.

**Method 2: Manual**
1. Download `FanControl.OmenPlugin.dll`.
2. Create a new folder named `OmenPlugin` inside FanControl's installation `Plugins` directory.
   - Path structure: `FanControl Root\Plugins\OmenPlugin\`
3. Place the DLL into the newly created folder.
4. Restart FanControl application.

## 🛠️ Building

### Prerequisites
- .NET Framework 4.8 SDK
- MSBuild (included with Visual Studio or Build Tools for Visual Studio)

### Steps

**Option 1: Developer Command Prompt (Recommended)**
```cmd
cd <Project_Root>
msbuild FanControl.OmenPlugin.csproj -p:Configuration=Release -t:Rebuild
```

**Option 2: Visual Studio**
Open `FanControl.OmenPlugin.csproj`, set configuration to **Release**, and select **Rebuild Solution**.

## 💡 How It Works

- **Fan Control (0x2E)**: Controls CPU and GPU fan levels by sending two bytes of data.
- **Anti-Hijack (0x10)**: The BIOS tends to revert to "Auto" mode if idle. This plugin sends a "Read Fan Count" query before every "Set" command to act as a heartbeat, maintaining manual control privileges.
- **Value Mapping**:
  ```text
  Target Level = (Input Percentage / 100) * 64
  Example: 50% Input -> Level 32 (approx. 3200 RPM)
  ```

## 🐛 Troubleshooting

- **Plugin fails to load?**
  Ensure WMI services are running.
- **Controls are ineffective?**
  Close **OMEN Gaming Hub** as it may fight for control of the BIOS interface.

## 🔧 Enabling Logs

Logging is disabled by default for performance. To enable, uncomment the logic in `OmenPlugin.cs`:
```csharp
internal static void Log(string msg)
{
    // Uncomment the following line:
    // try { System.IO.File.AppendAllText(LogFile, $"[{DateTime.Now:HH:mm:ss}] {msg}\n"); } catch { }
}
```
