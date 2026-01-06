#!/bin/bash

# Setup script for .NET Core 8 GraphQL API

echo "Setting up .NET Core 8 GraphQL API with EF Core and PostgreSQL..."

# Check if .NET SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo ".NET SDK not found. Please install it first:"
    echo "  sudo apt install dotnet-sdk-8.0"
    echo "  or"
    echo "  sudo snap install dotnet-sdk --classic"
    exit 1
fi

echo "✓ .NET SDK found"

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore

if [ $? -ne 0 ]; then
    echo "Failed to restore packages"
    exit 1
fi

echo "✓ Packages restored"

# Check if PostgreSQL is accessible (optional check)
echo ""
echo "Note: Make sure PostgreSQL is running and the connection string in appsettings.json is correct"
echo ""

# Create migration
echo "Creating database migration..."
dotnet ef migrations add InitialCreate

if [ $? -ne 0 ]; then
    echo "Failed to create migration. Make sure you have EF Core tools installed:"
    echo "  dotnet tool install --global dotnet-ef"
    exit 1
fi

echo "✓ Migration created"

# Apply migration
echo "Applying migration to database..."
dotnet ef database update

if [ $? -ne 0 ]; then
    echo "Failed to apply migration. Check your PostgreSQL connection string in appsettings.json"
    exit 1
fi

echo "✓ Migration applied"

echo ""
echo "Setup complete! You can now run the application with:"
echo "  dotnet run"
echo ""
echo "GraphQL endpoint will be available at: http://localhost:5000/graphql"

