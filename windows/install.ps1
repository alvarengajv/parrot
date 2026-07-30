# Installation and Quick Run Script for ParrotWin
Param(
    [switch]$LaunchAtStartup
)

$PublishDir = Join-Path $PSScriptRoot "publish"
$ExePath = Join-Path $PublishDir "ParrotWin.exe"

if (-not (Test-Path $ExePath)) {
    Write-Host "🔨 Building standalone executable for ParrotWin..." -ForegroundColor Cyan
    dotnet publish "$PSScriptRoot/ParrotWin/ParrotWin.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $PublishDir
}

Write-Host "🚀 Launching ParrotWin..." -ForegroundColor Green
Start-Process $ExePath

if ($LaunchAtStartup) {
    $RegistryPath = "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
    Set-ItemProperty -Path $RegistryPath -Name "ParrotWin" -Value "`"$ExePath`""
    Write-Host "✅ ParrotWin added to Windows Startup!" -ForegroundColor Yellow
}
