@echo off
REM Build and Run Selenium Automation Tests in Headed Mode
REM This script builds the project and runs the tests with visible browser

echo.
echo ========================================
echo LeadrScore Selenium Automation Test Run
echo ========================================
echo.

REM Navigate to project directory
cd /d "%~dp0"

echo [INFO] Building project...
dotnet build

if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Build failed!
    pause
    exit /b 1
)

echo.
echo [INFO] Running tests in headed mode...
echo [INFO] Chrome browser window will be visible during execution
echo.

dotnet test --verbosity detailed --logger "console;verbosity=detailed"

if %ERRORLEVEL% NEQ 0 (
    echo [WARNING] Tests completed with errors. Check the output above.
) else (
    echo.
    echo [SUCCESS] All tests passed!
)

echo.
echo [INFO] Test report generated in: Reports\ExtentReport_*.html
echo.
pause
