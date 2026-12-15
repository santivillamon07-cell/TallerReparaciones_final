@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Instale el SDK de .NET 8 y vuelva a ejecutar. & pause & exit /b 1)
where sqllocaldb >nul 2>&1 || (echo Instale SQL Server Express LocalDB si no tiene una instancia configurada.)
dotnet restore
if errorlevel 1 (pause & exit /b 1)
dotnet run --launch-profile TallerReparaciones
pause
