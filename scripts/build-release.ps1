param(
    [string]$OutputDirectory = (Join-Path (Join-Path $PSScriptRoot '..') 'dist'),
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'Required tool not found: dotnet'
}
if (-not $env:KSP2_DIR -or -not (Test-Path -LiteralPath (Join-Path $env:KSP2_DIR 'KSP2_x64_Data/Managed') -PathType Container)) {
    throw 'Set KSP2_DIR to the KSP2 installation directory.'
}

$manifest = Get-Content -LiteralPath (Join-Path $root 'manifest.json') -Raw | ConvertFrom-Json
$swinfo = Get-Content -LiteralPath (Join-Path $root 'swinfo.json') -Raw | ConvertFrom-Json
$version = $manifest.version
if ($version -isnot [string] -or $version -cnotmatch '^[A-Za-z0-9][A-Za-z0-9.+-]*$') {
    throw 'Invalid manifest version.'
}
if ($swinfo.version -cne $version) {
    throw 'manifest.json and swinfo.json versions do not match.'
}

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$output = (Resolve-Path -LiteralPath $OutputDirectory).Path
$archive = Join-Path $output "Astrogation-$version.zip"
if ((Test-Path -LiteralPath $archive) -and -not $Force) {
    throw "Archive already exists: $archive (use -Force to replace it)"
}

$previousKsp2Dir = $env:KSP2_DIR
$stage = Join-Path $output ('.astrogation-release.' + [guid]::NewGuid().ToString('N'))
$stageCreated = $false
try {
    $env:KSP2_DIR = $previousKsp2Dir.TrimEnd([char[]]@('/', '\')) + [IO.Path]::DirectorySeparatorChar
    & dotnet build (Join-Path $root 'Astrogation.csproj') -c Release -t:Rebuild -p:SkipDeploy=true
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed with exit code $LASTEXITCODE."
    }

    New-Item -ItemType Directory -Path $stage | Out-Null
    $stageCreated = $true
    $modDirectory = Join-Path $stage 'Astrogation'
    New-Item -ItemType Directory -Path $modDirectory | Out-Null
    Copy-Item -LiteralPath (Join-Path $root 'bin/Release/netstandard2.1/Astrogation.dll'), (Join-Path $root 'swinfo.json') -Destination $modDirectory
    $temporaryArchive = Join-Path $stage 'release.zip'
    Compress-Archive -LiteralPath $modDirectory -DestinationPath $temporaryArchive
    Move-Item -LiteralPath $temporaryArchive -Destination $archive -Force:$Force
    Write-Output "Created $archive"
}
finally {
    $env:KSP2_DIR = $previousKsp2Dir
    if ($stageCreated) {
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
}
