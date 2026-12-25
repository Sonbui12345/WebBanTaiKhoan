@echo off
title Shop ACC Sui Bon - Server Control
cd /d "%~dp0"

echo ===================================================
echo       DANG KHOI DONG SHOP ACC SUI BON...
echo ===================================================

:: Kiem tra quyen Administrator, neu chua co thi tu dong xin quyen de bat SQL Server
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [!] Dang yeu cau quyen Administrator de khoi dong SQL Server...
    powershell -NoProfile -ExecutionPolicy Bypass -Command "Start-Process cmd -ArgumentList '/c `\"%~f0`\"' -Verb RunAs"
    exit /b
)

:: 1. Tat cac tien trinh cu neu con ton tai
taskkill /F /IM dotnet.exe >nul 2>&1
taskkill /F /IM cloudflared.exe >nul 2>&1
taskkill /F /IM ngrok.exe >nul 2>&1

:: 2. Bat dich vu SQL Server
echo [1/2] Dang kiem tra va bat SQL Server (MSSQLSERVER)...
net start MSSQLSERVER >nul 2>&1

:: 3. Khoi dong Web App (Cổng 5212)
echo [2/2] Dang bat Web App (http://localhost:5212)...
start "WebBanAcc - Dotnet Core" /min dotnet run --project "D:\web_ban_acc\WebBanAcc\WebBanAcc.csproj" --urls "http://localhost:5212"

:: Cho Web khoi dong va mo trinh duyet
echo [*] Dang doi Web khoi dong va mo trinh duyet...
timeout /t 5 /nobreak >nul

start http://localhost:5212

echo.
echo ===================================================
echo    SHOP DA SAN SANG TAI: http://localhost:5212
echo ===================================================
echo  - Chay truc tiep tren may voi HTTP, khong lo loi SSL/chung chi.
echo  - Khong tat cua so nay khi dang dung Web.
echo ===================================================
pause
