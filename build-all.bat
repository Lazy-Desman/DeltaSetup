@echo off
setlocal
rem Builds and packages the installer for each runtime given (default: all four).
pushd "%~dp0"

set "RIDS=%*"
if "%RIDS%"=="" set "RIDS=win-x64 linux-x64 osx-x64 osx-arm64"

rem Only pause once at the end, not in every script called from here.
set "PAUSE_AT_END=1"
if defined NOPAUSE set "PAUSE_AT_END="
if defined CI set "PAUSE_AT_END="
set "NOPAUSE=1"

for %%R in (%RIDS%) do (
    call :build %%R
    if errorlevel 1 goto :failed
)

echo.
echo Done. The files are in artifacts\dist.
popd
if defined PAUSE_AT_END pause
exit /b 0

:failed
echo.
echo Build failed.
popd
if defined PAUSE_AT_END pause
exit /b 1

:build
echo.
echo === %1 ===
call tools\build-gui.bat %1
if errorlevel 1 exit /b 1
rem build-gui.bat already packages the macOS builds
set "RID=%1"
if /i "%RID:~0,4%"=="osx-" exit /b 0
call tools\package.bat %1
exit /b
