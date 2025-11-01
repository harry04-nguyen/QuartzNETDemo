@echo off
REM ================================================================
REM Quartz.NET SQL Server Database Setup Script
REM ================================================================
REM This batch file helps you set up the SQL Server database for Quartz.NET
REM
REM Prerequisites:
REM   - SQL Server installed (Express, Developer, or Standard)
REM   - sqlcmd utility (installed with SQL Server)
REM
REM Usage:
REM   1. Update the connection parameters below
REM   2. Run this script: setup-database.bat
REM ================================================================

echo.
echo ============================================================
echo Quartz.NET SQL Server Database Setup
echo ============================================================
echo.

REM ================================================================
REM CONFIGURATION - Update these values for your environment
REM ================================================================

set SERVER=localhost
set USERNAME=sa
set PASSWORD=YourStrong@Passw0rd

REM ================================================================
REM Don't modify below this line
REM ================================================================

echo Server: %SERVER%
echo Username: %USERNAME%
echo.
echo This will:
echo   1. Create the QuartzDB database
echo   2. Create all required Quartz.NET tables
echo.
echo Press Ctrl+C to cancel, or
pause

echo.
echo Executing SQL setup script...
echo.

sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -i "%~dp0Database\QuartzSetup.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ============================================================
    echo SUCCESS! Database setup completed successfully.
    echo ============================================================
echo.
    echo Database: QuartzDB
    echo Server: %SERVER%
    echo.
    echo Next steps:
    echo   1. Update connection string in appsettings.json
    echo   2. Enable SQL Server persistence in Program.cs
    echo   3. Run: dotnet run
    echo.
) else (
    echo.
    echo ============================================================
    echo ERROR! Database setup failed.
    echo ============================================================
    echo.
    echo Please check:
    echo   1. SQL Server is running
    echo   2. Username and password are correct
    echo   3. sqlcmd utility is in your PATH
    echo.
 echo You can also run the script manually:
  echo   1. Open SQL Server Management Studio
    echo   2. Connect to %SERVER%
    echo 3. Open file: Database\QuartzSetup.sql
    echo   4. Execute the script
    echo.
)

pause
