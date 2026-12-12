@echo off
setlocal
cd /d "%~dp0"
set "PATH=%ProgramFiles%\Docker\Docker\resources\bin;%ProgramFiles%\dotnet;%PATH%"
set "SHOP_URL=http://localhost:8085"
docker compose version >nul 2>&1
if errorlevel 1 goto local
docker info >nul 2>&1
if errorlevel 1 goto local
docker compose up --build -d
if errorlevel 1 goto failed
echo Waiting for catalog...
powershell.exe -NoProfile -Command "for($i=0;$i -lt 60;$i++){try{if((Invoke-WebRequest -UseBasicParsing -Uri '%SHOP_URL%' -TimeoutSec 3).StatusCode -eq 200){exit 0}}catch{};Start-Sleep -Seconds 1};exit 1"
if errorlevel 1 goto failed
start "" "%SHOP_URL%"
exit /b 0
:local
dotnet --list-sdks | findstr /b "8." >nul
if errorlevel 1 goto failed
echo Open %SHOP_URL% after the application starts.
dotnet run --project "ComfortHome.csproj" --no-launch-profile --urls "http://localhost:8085"
exit /b %errorlevel%
:failed
echo Start Docker Desktop or install .NET 8 SDK and try again.
pause
exit /b 1