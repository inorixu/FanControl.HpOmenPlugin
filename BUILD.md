# FanControl.OmenPlugin 编译说明

## 环境要求
- .NET Framework 4.8 SDK
- MSBuild（随 Visual Studio 2017 或更高版本安装）

## 快速编译

### 方法一：使用 build.bat（推荐）
双击项目目录下的 `build.bat`。脚本会自动通过 `vswhere` 查找 MSBuild 路径并执行编译。

### 方法二：使用开发者命令提示符
打开 **Developer Command Prompt for VS**，进入项目目录执行：

```cmd
msbuild FanControl.OmenPlugin.csproj /p:Configuration=Release /t:Rebuild
```

### 方法三：使用 Visual Studio
1. 用 Visual Studio 打开 `FanControl.OmenPlugin.csproj`
2. 选择配置为 **Release**
3. 菜单：**生成** > **重新生成解决方案**

## 编译产物
编译成功后，DLL 位于：
```
bin\Release\FanControl.OmenPlugin.dll
```

## 常见问题

### Q: 双击 build.bat 提示 "MSBuild not found"
**原因：** 脚本未能自动找到 MSBuild 路径。
**解决：** 请使用 **Developer Command Prompt for VS** 打开终端并手动执行 msbuild 命令。

### Q: 提示 "找不到 FanControl.Plugins.dll"
**解决：** 确保 `Dlls/` 目录下有 `FanControl.Plugins.dll` 文件

### Q: 提示 ".NET Framework 4.8 未安装"
**解决：** 安装 [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48)
