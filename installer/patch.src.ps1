<#
  Mortal Shell II — беларускі пераклад: усталёўшчык / Belarusian translation installer.
  patch.ps1 -Action Install|Remove [-GamePath "<папка гульні>"] [-Quiet]
  У папку гульні дадаюцца толькі тры файлы / Only three files are added:
    MortalShell2\Content\Paks\~mods\Belarusian_P.pak, .utoc, .ucas
  Файлы гульні і захаваньні не мяняюцца / Game files and saves are not changed.
#>
param([ValidateSet('Install','Remove')][string]$Action = 'Install', [string]$GamePath = '', [switch]$Quiet)
$ErrorActionPreference = 'Stop'
$AppId = '2584270'; $GameDirName = 'Sparta'; $TestedBuild = '27498299'; $Version = '{VERSION}'
$PaksRel = 'MortalShell2\Content\Paks'; $Names = 'Belarusian_P.pak','Belarusian_P.utoc','Belarusian_P.ucas'

function Say([string]$be, [string]$en) { if (-not $Quiet) { Write-Host $be; if ($en) { Write-Host ('  ' + $en) -ForegroundColor DarkGray } } }
function IsGame([string]$p) { return $p -and (Test-Path -LiteralPath (Join-Path $p "$PaksRel\global.utoc")) }
function SteamLibs {
    $libs = @()
    foreach ($key in 'HKCU:\Software\Valve\Steam','HKLM:\SOFTWARE\WOW6432Node\Valve\Steam','HKLM:\SOFTWARE\Valve\Steam') {
        try { $v = Get-ItemProperty -Path $key -ErrorAction Stop; foreach ($n in 'SteamPath','InstallPath') { if ($v.$n) { $libs += ($v.$n -replace '/','\') } } } catch {}
    }
    foreach ($s in @($libs)) {
        $vdf = Join-Path $s 'steamapps\libraryfolders.vdf'
        if (Test-Path -LiteralPath $vdf) { foreach ($m in [regex]::Matches((Get-Content -LiteralPath $vdf -Raw -Encoding UTF8), '"path"\s+"([^"]+)"')) { $libs += ($m.Groups[1].Value -replace '\\\\','\') } }
    }
    return ($libs | Select-Object -Unique)
}
function FindGame {
    $d = $PSScriptRoot
    while ($d) { if (IsGame $d) { return $d }; $p = Split-Path -Parent $d; if (-not $p -or $p -eq $d) { break }; $d = $p }
    foreach ($l in (SteamLibs)) {
        $acf = Join-Path $l "steamapps\appmanifest_$AppId.acf"; $dir = $GameDirName
        if (Test-Path -LiteralPath $acf) { $m = [regex]::Match((Get-Content -LiteralPath $acf -Raw -Encoding UTF8), '"installdir"\s+"([^"]+)"'); if ($m.Success) { $dir = $m.Groups[1].Value } }
        $c = Join-Path $l "steamapps\common\$dir"; if (IsGame $c) { return $c }
    }
    foreach ($drv in (Get-PSDrive -PSProvider FileSystem | ForEach-Object { $_.Root })) {
        foreach ($sub in 'SteamLibrary\steamapps\common','Steam\steamapps\common','Program Files (x86)\Steam\steamapps\common','Program Files\Steam\steamapps\common','Games\Steam\steamapps\common','Games') {
            $c = Join-Path $drv (Join-Path $sub $GameDirName); if (IsGame $c) { return $c }
        }
    }
    return $null
}
function AskFolder {
    if ($Quiet) { return $null }
    try {
        Add-Type -AssemblyName System.Windows.Forms
        $dlg = New-Object System.Windows.Forms.FolderBrowserDialog
        $dlg.Description = 'Пакажыце папку гульні Mortal Shell II (звычайна steamapps\common\Sparta) / Select the Mortal Shell II folder'
        if ($dlg.ShowDialog() -eq 'OK') { return $dlg.SelectedPath }
    } catch {}
    return (Read-Host 'Папка гульні / Game folder')
}
function GameBuild([string]$game) {
    $acf = Join-Path (Split-Path -Parent (Split-Path -Parent $game)) "appmanifest_$AppId.acf"
    if (Test-Path -LiteralPath $acf) { $m = [regex]::Match((Get-Content -LiteralPath $acf -Raw -Encoding UTF8), '"buildid"\s+"(\d+)"'); if ($m.Success) { return $m.Groups[1].Value } }
    return ''
}

if (-not $GamePath) { $GamePath = FindGame }
if (-not $GamePath -or -not (IsGame $GamePath.Trim('"'))) { Say 'Не знайшоў гульню аўтаматычна.' 'Game folder not found automatically.'; $GamePath = AskFolder }
if (-not $GamePath -or -not (IsGame $GamePath.Trim('"'))) { Say 'Папка гульні ня знойдзеная. Нічога ня зьменена.' 'Game folder not found. Nothing was changed.'; exit 2 }
$Game = [IO.Path]::GetFullPath($GamePath.Trim('"')).TrimEnd('\')
$Paks = Join-Path $Game $PaksRel; $Mods = Join-Path $Paks '~mods'
$run = @(Get-Process -Name 'MortalShell2*' -ErrorAction SilentlyContinue | Where-Object { -not $_.Path -or $_.Path.StartsWith($Game + '\', [StringComparison]::OrdinalIgnoreCase) })
if ($run.Count) { Say 'Спачатку закрыйце гульню.' 'Close the game first.'; exit 3 }

if ($Action -eq 'Remove') {
    $n = 0
    foreach ($f in $Names) { $p = Join-Path $Mods $f; if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force; $n++ } }
    if ((Test-Path -LiteralPath $Mods) -and -not (Get-ChildItem -LiteralPath $Mods -Force)) { Remove-Item -LiteralPath $Mods -Force }
    if ($n) { Say 'Пераклад выдалены. Гульня і захаваньні не закранутыя.' 'Translation removed. The game and saves are untouched.' } else { Say 'Пераклад ня быў усталяваны.' 'The translation was not installed.' }
    exit 0
}

foreach ($f in $Names) { if (-not (Test-Path -LiteralPath (Join-Path $PSScriptRoot "files\$f"))) { Say 'Архіў распакаваны не цалкам: распакуйце яго яшчэ раз.' 'The archive is incomplete: extract it again.'; exit 4 } }
if (-not (Test-Path -LiteralPath $Mods)) { New-Item -ItemType Directory -Path $Mods | Out-Null }
foreach ($f in $Names) { Copy-Item -LiteralPath (Join-Path $PSScriptRoot "files\$f") -Destination (Join-Path $Mods $f) -Force }
# Назва мовы ў меню ляжыць у файле самой гульні, таму зьмененая копія зьбіраецца тут, на вашым кампутары.
$menu = $false
$tmp = Join-Path ([IO.Path]::GetTempPath()) ('ms2be_' + [Guid]::NewGuid().ToString('N'))
try {
    Add-Type -TypeDefinition ([IO.File]::ReadAllText((Join-Path $PSScriptRoot 'files\menu_name.cs'), [Text.Encoding]::UTF8))
    New-Item -ItemType Directory -Path $tmp | Out-Null
    [MenuName]::Make((Join-Path $Paks 'pakchunk4-Windows'), '3f1aee7cba89c01100000001', 'РУССКИЙ (Russian)', '    БЕЛАРУСКАЯ   ', (Join-Path $tmp 'Belarusian_P'))
    foreach ($f in 'Belarusian_P.ucas','Belarusian_P.utoc') { Copy-Item -LiteralPath (Join-Path $tmp $f) -Destination (Join-Path $Mods $f) -Force }
    $menu = $true
} catch {
    foreach ($f in 'Belarusian_P.ucas','Belarusian_P.utoc') { Copy-Item -LiteralPath (Join-Path $PSScriptRoot "files\$f") -Destination (Join-Path $Mods $f) -Force }
} finally { if (Test-Path -LiteralPath $tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force } }
Say ''
Say "Гатова! Беларускі пераклад усталяваны (v$Version)." "Done! The Belarusian translation is installed (v$Version)."
Say "  $Mods"
if ($menu) { Say 'У гульні выберыце мову «БЕЛАРУСКАЯ» (яна стаіць на месцы расейскай).' 'In the game choose the language "БЕЛАРУСКАЯ" (it takes the place of Russian).' }
else { Say 'У гульні выберыце мову «РУССКИЙ»: тэкст будзе беларускі. Перайменаваць пункт у гэтай вэрсіі гульні не ўдалося.' 'In the game choose "РУССКИЙ": the text will be Belarusian. The menu item could not be renamed in this game version.' }
$b = GameBuild $Game
if ($b -and $b -ne $TestedBuild) { Say "Увага: вэрсія гульні $b, пераклад правераны на $TestedBuild. Новыя радкі могуць быць па-ангельску." "Note: game build $b, translation tested on $TestedBuild. New lines may be in English." }
exit 0
