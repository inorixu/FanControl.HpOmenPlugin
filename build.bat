@echo off
setlocal

:: Try to find MSBuild using vswhere (installed with Visual Studio 2017 and later)
set "MSBUILD="
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe 2^>nul`) do (
    set "MSBUILD=%%i"
)

if not defined MSBUILD (
    echo Error: MSBuild not found automatically.
    echo Please run this script from "Developer Command Prompt for VS" or ensure vswhere.exe is installed.
    goto :end
)

echo ========================================
echo Building FanControl.OmenPlugin Release
echo ========================================
echo Using MSBuild: %MSBUILD%
echo.

"%MSBUILD%" "%~dp0FanControl.OmenPlugin.csproj" /p:Configuration=Release /t:Rebuild /nologo /v:minimal

echo.
if %errorlevel% equ 0 (
    echo [SUCCESS] Build completed!
    echo [OUTPUT]  bin\Release\FanControl.OmenPlugin.dll
) else (
    echo [FAILED] Build failed with error code %errorlevel%
)
echo ========================================

:end
pause
