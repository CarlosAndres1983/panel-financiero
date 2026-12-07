<#
.SYNOPSIS
    Crea la base TorpedoVB y carga esquema, datos y procedimientos.

.EXAMPLE
    .\crear-bd.ps1
    .\crear-bd.ps1 -Servidor "(localdb)\MSSQLLocalDB"
#>
param(
    [string]$Servidor = ".\SQLEXPRESS"
)

$ErrorActionPreference = "Stop"
$carpeta = Split-Path -Parent $MyInvocation.MyCommand.Path

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmd) {
    $sqlcmd = "C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\180\Tools\Binn\SQLCMD.EXE"
}

if (-not (Test-Path $sqlcmd)) {
    throw "No se encontro sqlcmd. Instala SQL Server Express o ejecuta los scripts desde SSMS."
}

$scripts = @(
    "001_esquema.sql",
    "002_datos_prueba.sql",
    "003_procedimientos.sql"
)

foreach ($script in $scripts) {
    $ruta = Join-Path $carpeta $script
    Write-Host "Ejecutando $script ..." -ForegroundColor Cyan
    & $sqlcmd -S $Servidor -E -C -b -f 65001 -i $ruta
    if ($LASTEXITCODE -ne 0) {
        throw "Fallo $script (codigo $LASTEXITCODE)."
    }
}

Write-Host "Base TorpedoVB lista en $Servidor." -ForegroundColor Green
