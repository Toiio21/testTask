#!/bin/bash

echo "==============================================================================="
echo "Building Employee Management Application"
echo "==============================================================================="

echo ""
echo "Checking .NET installation..."
if ! command -v dotnet &> /dev/null; then
    echo "ERROR: .NET is not installed or not in PATH"
    echo "Please install .NET 6.0 SDK from https://dotnet.microsoft.com/download"
    exit 1
fi

dotnet --version

echo ""
echo "Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "ERROR: Failed to restore packages"
    exit 1
fi

echo ""
echo "Building application in Release mode..."
dotnet build --configuration Release --no-restore
if [ $? -ne 0 ]; then
    echo "ERROR: Build failed"
    exit 1
fi

echo ""
echo "==============================================================================="
echo "Build completed successfully!"
echo "==============================================================================="
echo ""
echo "The application has been built in: bin/Release/net6.0-windows/"
echo "Note: This is a Windows Forms application and requires Windows to run."
echo ""