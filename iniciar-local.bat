@echo off
REM SEMANA15 - Ejecuta los 3 servicios en local, cada uno en su propia ventana.
REM Requisitos: .NET 10 SDK, la base GimnasioDB en SQL Server y los User Secrets de la S14
REM (ConnectionStrings:GimnasioDB y Jwt:Clave en Gimnasio.Api).
cd /d "%~dp0"

echo Copiando la clave JWT de Gimnasio.Api al gateway y al microservicio 2...
set "CLAVE="
for /f "tokens=1,* delims==" %%a in ('dotnet user-secrets list --project Gimnasio.Api ^| findstr /b /c:"Jwt:Clave"') do set "CLAVE=%%b"
if not defined CLAVE (
  echo.
  echo No se encontro Jwt:Clave en los User Secrets de Gimnasio.Api.
  echo Configurala primero, por ejemplo:
  echo   dotnet user-secrets set "Jwt:Clave" "una-clave-de-al-menos-32-caracteres" --project Gimnasio.Api
  pause
  exit /b 1
)
set "CLAVE=%CLAVE:~1%"
dotnet user-secrets set "Jwt:Clave" "%CLAVE%" --project GatewayApi >nul
dotnet user-secrets set "Jwt:Clave" "%CLAVE%" --project Gimnasio.Entrenadores >nul

start "Gimnasio.Api - puerto 5080" cmd /k dotnet run --project Gimnasio.Api
start "Gimnasio.Entrenadores - puerto 5081" cmd /k dotnet run --project Gimnasio.Entrenadores
echo Esperando a que arranquen los microservicios...
timeout /t 20 /nobreak >nul
start "GatewayApi - puerto 5000" cmd /k dotnet run --project GatewayApi
timeout /t 15 /nobreak >nul
start "" http://localhost:5000/pruebas.html
