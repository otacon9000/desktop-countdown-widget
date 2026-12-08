@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo ERROR: .NET 8 SDK is required to build this project.
 pause
 exit /b 1
)
if exist "portable" rmdir /s /q "portable"
dotnet publish "CountdownWidget.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:DebugSymbols=false -p:PublishDir="%CD%\portable\"
if errorlevel 1 (
 echo Build failed.
 pause
 exit /b 1
)
echo.
echo Files in portable folder:
dir /b "portable"
echo.
echo Share CountdownWidget.exe from the portable folder.
pause
