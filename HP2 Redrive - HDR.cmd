@echo off
cd /d "%~dp0" || exit /b 1
"Redrive-HDR\HDRProfil.exe"
if errorlevel 1 pause
