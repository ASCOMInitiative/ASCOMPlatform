@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" echo .NET Framework 4 compiler not found: "%CSC%" & pause & exit /b 1
"%CSC%" /nologo /platform:x86 /out:RegistryHandleLeakDemo.exe RegistryHandleLeakDemo.cs
if errorlevel 1 echo Build failed. & pause & exit /b 1
RegistryHandleLeakDemo.exe
