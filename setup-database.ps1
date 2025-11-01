# ================================================================
# Quartz.NET SQL Server Database Setup Script (PowerShell)
# ================================================================
# This script helps you set up the SQL Server database for Quartz.NET
#
# Prerequisites:
#   - SQL Server installed (Express, Developer, or Standard)
#   - SqlServer PowerShell module (Install-Module -Name SqlServer)
#
# Usage:
#   .\setup-database.ps1
# ================================================================

Write-Host ""
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "Quartz.NET SQL Server Database Setup" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host ""

# ================================================================
# CONFIGURATION - Update these values for your environment
# ================================================================

$Server = "localhost"
$Username = "sa"
$Password = "YourStrong@Passw0rd"
$Database = "QuartzDB"

# ================================================================
# Script Execution
# ================================================================

Write-Host "Server: $Server" -ForegroundColor Yellow
Write-Host "Username: $Username" -ForegroundColor Yellow
Write-Host "Database: $Database" -ForegroundColor Yellow
Write-Host ""
Write-Host "This will:" -ForegroundColor Green
Write-Host "  1. Create the QuartzDB database" -ForegroundColor Green
Write-Host "  2. Create all required Quartz.NET tables" -ForegroundColor Green
Write-Host ""

$confirmation = Read-Host "Continue? (Y/N)"
if ($confirmation -ne 'Y' -and $confirmation -ne 'y') {
    Write-Host "Operation cancelled." -ForegroundColor Yellow
    exit
}

Write-Host ""
Write-Host "Executing SQL setup script..." -ForegroundColor Cyan
Write-Host ""

$scriptPath = Join-Path $PSScriptRoot "Database\QuartzSetup.sql"

try {
    # Check if SqlServer module is available
    if (-not (Get-Module -ListAvailable -Name SqlServer)) {
        Write-Host "SqlServer module not found. Attempting to install..." -ForegroundColor Yellow
 Install-Module -Name SqlServer -Force -AllowClobber -Scope CurrentUser
    }

    Import-Module SqlServer -ErrorAction Stop

 # Read the SQL script
    $sqlScript = Get-Content -Path $scriptPath -Raw

    # Execute the script
    Invoke-Sqlcmd -ServerInstance $Server -Username $Username -Password $Password -Query $sqlScript -Verbose

    Write-Host ""
    Write-Host "============================================================" -ForegroundColor Green
    Write-Host "SUCCESS! Database setup completed successfully." -ForegroundColor Green
    Write-Host "============================================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Database: $Database" -ForegroundColor Cyan
    Write-Host "Server: $Server" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "  1. Update connection string in appsettings.json" -ForegroundColor Yellow
    Write-Host "  2. Enable SQL Server persistence in Program.cs" -ForegroundColor Yellow
    Write-Host "  3. Run: dotnet run" -ForegroundColor Yellow
    Write-Host ""
}
catch {
    Write-Host ""
    Write-Host "============================================================" -ForegroundColor Red
    Write-Host "ERROR! Database setup failed." -ForegroundColor Red
    Write-Host "============================================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error details:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check:" -ForegroundColor Yellow
    Write-Host "  1. SQL Server is running" -ForegroundColor Yellow
    Write-Host "  2. Username and password are correct" -ForegroundColor Yellow
    Write-Host "  3. SqlServer PowerShell module is installed" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Alternative method:" -ForegroundColor Cyan
    Write-Host "  1. Open SQL Server Management Studio" -ForegroundColor Cyan
    Write-Host "  2. Connect to $Server" -ForegroundColor Cyan
    Write-Host "  3. Open file: Database\QuartzSetup.sql" -ForegroundColor Cyan
    Write-Host "  4. Execute the script (F5)" -ForegroundColor Cyan
    Write-Host ""
}

Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
