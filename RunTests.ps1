#!/usr/bin/env pwsh

# LeadrScore Selenium Automation Test Runner
# Runs tests in headed mode (visible browser)

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "LeadrScore Selenium Automation Test Run" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Navigate to script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

# Check if .NET SDK is installed
Write-Host "[INFO] Checking .NET SDK..." -ForegroundColor Cyan
try {
    $dotnetVersion = dotnet --version
    Write-Host "[SUCCESS] .NET SDK version: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "[ERROR] .NET SDK not found. Please install .NET 8.0 or later from https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}

# Restore packages
Write-Host ""
Write-Host "[INFO] Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Package restoration failed!" -ForegroundColor Red
    exit 1
}

# Build project
Write-Host ""
Write-Host "[INFO] Building project..." -ForegroundColor Cyan
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Build failed!" -ForegroundColor Red
    exit 1
}

# Run tests in headed mode
Write-Host ""
Write-Host "[INFO] Running tests in HEADED mode..." -ForegroundColor Cyan
Write-Host "[INFO] Chrome browser window will be VISIBLE during test execution" -ForegroundColor Yellow
Write-Host ""

dotnet test --verbosity detailed --logger "console;verbosity=detailed"

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "[SUCCESS] All tests passed!" -ForegroundColor Green
} else {
    Write-Host ""
    Write-Host "[WARNING] Tests completed with some failures. Check the output above." -ForegroundColor Yellow
}

# Display report location
Write-Host ""
Write-Host "[INFO] Test report location: Reports/ExtentReport_*.html" -ForegroundColor Cyan
Write-Host ""
