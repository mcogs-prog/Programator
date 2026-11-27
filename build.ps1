# PROGRAMATOR 3.0.0 — Skrypt budowania (.NET 8 win-x64 + Inno Setup 6/7 + Portable ZIP)
$ErrorActionPreference = "Stop"

Write-Host "=== PROGRAMATOR 3.0.0 — Budowanie pod Windows 11 (x64) ===" -ForegroundColor Cyan

if (Test-Path ".\publish") { Remove-Item -Recurse -Force ".\publish" }
if (-not (Test-Path ".\Output")) { New-Item -ItemType Directory -Path ".\Output" | Out-Null }

Write-Host "[1/3] Kompilacja .NET 8 WPF (self-contained win-x64)..." -ForegroundColor Yellow
dotnet clean Programator.csproj -c Release
dotnet publish Programator.csproj -c Release -r win-x64 --self-contained true -o ".\publish\win-x64"

if ($LASTEXITCODE -ne 0) {
    Write-Host "BŁĄD kompilacji dotnet publish!" -ForegroundColor Red
    exit 1
}

Write-Host "[2/3] Tworzenie paczki przenośnej ZIP..." -ForegroundColor Yellow
$zipPath = ".\Output\Programator-3.0.0-win-x64-portable.zip"
if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
Compress-Archive -Path ".\publish\win-x64\*" -DestinationPath $zipPath

Write-Host "[3/3] Kompilacja instalatora Inno Setup (ISCC.exe)..." -ForegroundColor Yellow
$isccPaths = @(
    "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 7\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "ISCC.exe"
)
$iscc = $null
foreach ($p in $isccPaths) {
    if (Get-Command $p -ErrorAction SilentlyContinue) {
        $iscc = $p
        break
    }
}

if ($null -eq $iscc) {
    $found = Get-ChildItem -Path "${env:ProgramFiles(x86)}", "${env:ProgramFiles}", "$env:LOCALAPPDATA\Programs" -Filter "ISCC.exe" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($found) { $iscc = $found.FullName }
}

if ($null -eq $iscc) {
    Write-Host "Nie znaleziono ISCC.exe (Inno Setup). Paczka portable ZIP jest gotowa w folderze Output." -ForegroundColor Magenta
} else {
    Write-Host "Używam: $iscc" -ForegroundColor Gray
    & $iscc ".\Programator_Setup.iss"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "GOTOWE! Instalator: .\Output\Programator-Setup-3.0.0-x64.exe" -ForegroundColor Green
    } else {
        Write-Host "BŁĄD kompilacji Inno Setup!" -ForegroundColor Red
        exit 1
    }
}
