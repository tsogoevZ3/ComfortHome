@echo off
cd /d "%~dp0"
docker info >nul 2>&1
if errorlevel 1 (
 echo Start Docker Desktop and run again.
 pause
 exit /b 1
)
if not exist .env powershell -NoProfile -Command "'DB_PASSWORD='+[guid]::NewGuid().ToString('N') | Set-Content -Encoding ASCII .env"
docker compose up -d --build
if errorlevel 1 (
 pause
 exit /b 1
)
powershell -NoProfile -Command "for($i=0;$i -lt 60;$i++){try{if((Invoke-WebRequest -UseBasicParsing http://localhost:8085).StatusCode -eq 200){Start-Process http://localhost:8085;exit 0}}catch{};Start-Sleep 2};exit 1"
if errorlevel 1 docker compose logs web
pause