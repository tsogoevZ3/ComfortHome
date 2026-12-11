@echo off
setlocal
cd /d "%~dp0"
set "SHOP_URL=http://localhost:8085/"
set "DB_PASSWORD="

docker compose version >nul 2>&1
if errorlevel 1 goto docker_error
docker info >nul 2>&1
if errorlevel 1 goto docker_error

if not exist ".env" (
    docker volume inspect comforthome_comfort_data >nul 2>&1
    if not errorlevel 1 goto existing_database
    echo Creating local database settings...
    powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $p=Join-Path (Get-Location) '.env'; $s=[IO.File]::Open($p,[IO.FileMode]::CreateNew); try { $bytes=[Text.Encoding]::ASCII.GetBytes('DB_PASSWORD='+[guid]::NewGuid().ToString('N')+[Environment]::NewLine); $s.Write($bytes,0,$bytes.Length) } finally { $s.Dispose() }"
    if errorlevel 1 goto failed
)

echo Starting ComfortHome and PostgreSQL...
docker compose --env-file ".env" -p comforthome up --build -d --wait --wait-timeout 120
if errorlevel 1 goto failed

echo Waiting for the catalog...
powershell.exe -NoProfile -Command "for($i=0;$i -lt 30;$i++){ try { $r=Invoke-WebRequest -UseBasicParsing -Uri '%SHOP_URL%' -TimeoutSec 3; if($r.StatusCode -eq 200){exit 0} } catch {}; Start-Sleep -Seconds 1 }; exit 1"
if errorlevel 1 goto catalog_error

start "" "%SHOP_URL%"
exit /b 0

:docker_error
echo Start Docker Desktop and run this file again.
goto failed

:existing_database
echo An existing PostgreSQL volume was found. Restore the original .env file
echo from the previous installation, then run this file again.
goto failed

:catalog_error
echo The catalog did not respond. Check the web service log:
docker compose --env-file ".env" -p comforthome logs --tail 25 web
goto failed

:failed
echo ComfortHome could not start.
pause
exit /b 1
