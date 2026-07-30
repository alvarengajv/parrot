# Script de Instalação e Execução Direta do ParrotWin
Param(
    [switch]$LaunchAtStartup
)

$PublishDir = Join-Path $PSScriptRoot "publish"
$ExePath = Join-Path $PublishDir "ParrotWin.exe"

if (-not (Test-Path $ExePath)) {
    Write-Host "🔨 Gerando executável autônomo (Standalone) do ParrotWin..." -ForegroundColor Cyan
    dotnet publish "$PSScriptRoot/ParrotWin/ParrotWin.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $PublishDir
}

Write-Host "🚀 Iniciando o ParrotWin..." -ForegroundColor Green
Start-Process $ExePath

if ($LaunchAtStartup) {
    $RegistryPath = "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
    Set-ItemProperty -Path $RegistryPath -Name "ParrotWin" -Value "`"$ExePath`""
    Write-Host "✅ ParrotWin adicionado à inicialização do Windows!" -ForegroundColor Yellow
}
