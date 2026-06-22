# Architecture

## Overview
The modernized solution follows a layered .NET 8 structure:

- **Website**: ASP.NET Core Razor Pages presentation layer
- **TIS.GSP.Business**: business services and orchestration
- **TIS.GSP.Business.Interfaces**: contracts and abstractions
- **TIS.GSP.Data**: persistence and data access
- **TIS.GSP.Events**: event compatibility module retained as a .NET 8 class library

## Key Modernization Decisions
- Replaced legacy startup patterns with `Program.cs`.
- Replaced legacy configuration with `appsettings.json`.
- Standardized logging on Serilog and Microsoft.Extensions.Logging abstractions.
- Standardized project files on SDK-style `net8.0`.
