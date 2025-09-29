@echo off
echo ===============================================================================
echo Building Employee Management Application
echo ===============================================================================

echo.
echo Checking .NET installation...
dotnet --version
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: .NET is not installed or not in PATH
    echo Please install .NET 6.0 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo.
echo Restoring NuGet packages...
dotnet restore
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)

echo.
echo Building application in Release mode...
dotnet build --configuration Release --no-restore
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Build failed
    pause
    exit /b 1
)

echo.
echo ===============================================================================
echo Build completed successfully!
echo ===============================================================================
echo.
echo The application has been built in: bin\Release\net6.0-windows\
echo To run the application, execute: bin\Release\net6.0-windows\EmployeeManagementApp.exe
echo.
pause