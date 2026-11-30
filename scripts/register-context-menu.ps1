param(
    [Parameter(Mandatory = $false)]
    [ValidateSet("install", "uninstall")]
    [string]$Action = "install",

    [Parameter(Mandatory = $false)]
    [switch]$Uninstall,

    [Parameter(Mandatory = $false)]
    [string]$ExePath
)

if ($Uninstall) {
    $Action = "uninstall"
}

$RegistryLocations = @(
    "HKCU:\Software\Classes\*\shell\Omnidas",
    "HKCU:\Software\Classes\Directory\shell\Omnidas"
)

if ($Action -eq "uninstall") {
    foreach ($loc in $RegistryLocations) {
        if (Test-Path $loc) {
            Remove-Item -Path $loc -Recurse -Force
            Write-Host "Removed: $loc" -ForegroundColor Cyan
        }
    }
    Write-Host "Omnidas successfully removed from Windows Explorer context menu." -ForegroundColor Green
    return
}

if ([string]::IsNullOrWhiteSpace($ExePath)) {
    $Candidates = @(
        (Join-Path $PSScriptRoot "Omnidas.WinUI.exe"),
        (Join-Path $PSScriptRoot "..\Omnidas.WinUI.exe"),
        (Join-Path $PSScriptRoot "..\publish\Omnidas-win-x64\Omnidas.WinUI.exe"),
        (Join-Path $PSScriptRoot "..\src\Omnidas.WinUI\bin\Release\net10.0-windows10.0.26100.0\win-x64\Omnidas.WinUI.exe")
    )
    $ExePath = $Candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if ([string]::IsNullOrWhiteSpace($ExePath) -or -not (Test-Path $ExePath)) {
    Write-Host "Omnidas.WinUI.exe not found locally. Publishing portable release build..." -ForegroundColor Yellow
    $PublishDir = Join-Path $PSScriptRoot "..\publish\Omnidas-win-x64"
    dotnet publish (Join-Path $PSScriptRoot "..\src\Omnidas.WinUI\Omnidas.WinUI.csproj") `
        -c Release -r win-x64 --self-contained true `
        -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:PublishTrimmed=false `
        -o $PublishDir | Out-Null
    $ExePath = Join-Path $PublishDir "Omnidas.WinUI.exe"
}

$ResolvedExe = (Resolve-Path $ExePath).Path

foreach ($loc in $RegistryLocations) {
    New-Item -Path $loc -Force | Out-Null
    Set-ItemProperty -Path $loc -Name "(Default)" -Value "Convert with Omnidas..."
    Set-ItemProperty -Path $loc -Name "Icon" -Value "`"$ResolvedExe`",0"

    $cmdLoc = "$loc\command"
    New-Item -Path $cmdLoc -Force | Out-Null
    Set-ItemProperty -Path $cmdLoc -Name "(Default)" -Value "`"$ResolvedExe`" `"%1`""
}

Write-Host "Omnidas registered in Windows Explorer context menu -> $ResolvedExe" -ForegroundColor Green
