param(
    [string]$Runtime = "win-x64",
    [string]$Version = "",
    [switch]$SelfContained = $true,
    [switch]$SingleFile = $true
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "MustelidaePet\MustelidaePet.csproj"
$outDir = Join-Path $root ("dist\{0}" -f $Runtime)

if ([string]::IsNullOrWhiteSpace($Version)) {
    [xml]$projectXml = Get-Content -Path $project -Raw
    $detectedVersion = $projectXml.Project.PropertyGroup.Version | Select-Object -First 1
    if ([string]::IsNullOrWhiteSpace($detectedVersion)) {
        $detectedVersion = $projectXml.Project.PropertyGroup.AssemblyVersion | Select-Object -First 1
    }
    if ([string]::IsNullOrWhiteSpace($detectedVersion)) {
        $detectedVersion = "0.1.0"
    }
    $Version = $detectedVersion
}

$zipPath = Join-Path $root ("dist\MustelidaePet-v{0}-{1}.zip" -f $Version, $Runtime)

if (Test-Path $outDir) { Remove-Item $outDir -Recurse -Force }
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }

New-Item -ItemType Directory -Path $outDir -Force | Out-Null

$publishArgs = @(
    "publish", $project,
    "-c", "Release",
    "-r", $Runtime,
    "-o", $outDir,
    "/p:PublishSingleFile=$($SingleFile.IsPresent)",
    "/p:SelfContained=$($SelfContained.IsPresent)",
    "/p:IncludeNativeLibrariesForSelfExtract=true",
    "/p:EnableCompressionInSingleFile=true",
    "/p:PublishReadyToRun=true",
    "/p:DebugType=none",
    "/p:DebugSymbols=false"
)

Write-Host "Publishing MustelidaePet..." -ForegroundColor Cyan
& dotnet @publishArgs

Compress-Archive -Path (Join-Path $outDir "*") -DestinationPath $zipPath -Force

Write-Host "Done." -ForegroundColor Green
Write-Host "Version: $Version"
Write-Host "Publish folder: $outDir"
Write-Host "Zip package: $zipPath"
