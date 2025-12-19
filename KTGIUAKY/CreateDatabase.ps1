# Script t? ??ng t?o database
# Ch?y script này trong PowerShell v?i quy?n Administrator

param(
    [string]$ServerName = "LAPTOP-BQ356RG3\SQLEXPRESS03"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "T?O DATABASE QUANLYTINHHINHDICHBENH" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Ki?m tra SQL Server có ch?y không
Write-Host "1. Ki?m tra SQL Server ?ang ch?y..." -ForegroundColor Yellow
$sqlService = Get-Service -Name "MSSQL*" -ErrorAction SilentlyContinue | Where-Object {$_.Status -eq "Running"}

if ($sqlService) {
    Write-Host "   ? SQL Server ?ang ch?y" -ForegroundColor Green
} else {
    Write-Host "   ? SQL Server không ch?y. Vui lòng kh?i ??ng SQL Server!" -ForegroundColor Red
    exit
}

# ???ng d?n ??n file SQL
$scriptPath = Join-Path $PSScriptRoot "Database\CreateDatabase.sql"

if (-not (Test-Path $scriptPath)) {
    Write-Host "   ? Không tìm th?y file CreateDatabase.sql" -ForegroundColor Red
    exit
}

Write-Host ""
Write-Host "2. Th?c thi script SQL..." -ForegroundColor Yellow
Write-Host "   Server: $ServerName" -ForegroundColor Gray
Write-Host "   Script: $scriptPath" -ForegroundColor Gray

try {
    # Ch?y script SQL
    Invoke-Sqlcmd -ServerInstance $ServerName -InputFile $scriptPath -ErrorAction Stop
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "? T?O DATABASE THÀNH CÔNG!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Database: QUANLYTINHHINHDICHBENH" -ForegroundColor Cyan
    Write-Host "B?ng TrangThai: 4 b?n ghi" -ForegroundColor Cyan
    Write-Host "B?ng DiaPhuong: 5 b?n ghi" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "B?n có th? ch?y ?ng d?ng ngay bây gi?!" -ForegroundColor Yellow
    
} catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "? L?I KHI T?O DATABASE!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Chi ti?t l?i:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "H??ng d?n kh?c ph?c:" -ForegroundColor Yellow
    Write-Host "1. Ki?m tra tên SQL Server ?úng ch?a" -ForegroundColor White
    Write-Host "2. M? SQL Server Management Studio và ch?y script th? công" -ForegroundColor White
    Write-Host "3. Ki?m tra quy?n truy c?p SQL Server" -ForegroundColor White
}

Write-Host ""
Read-Host "Nh?n Enter ?? ?óng"
