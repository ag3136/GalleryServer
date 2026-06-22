# GalleryServer.Web

This module is the ASP.NET Core Razor Pages web front end for the migrated Gallery Server solution.

## Overview

The legacy ASP.NET Web Forms website has been modernized to .NET 8 and now runs as an ASP.NET Core application. The migration removed Web Forms dependencies and aligned the web layer with modern hosting, configuration, and logging patterns.

## Architecture

The current solution uses a layered structure:

- `TIS.GSP.Business.Interfaces` for contracts
- `TIS.GSP.Business` for business logic
- `TIS.GSP.Data` for data access
- `TIS.GSP.Events` for event-related functionality
- `Website` for the ASP.NET Core Razor Pages UI

## Migration Highlights

- Target framework updated to `net8.0`
- Legacy Web Forms startup replaced with `Program.cs`
- `Web.config` configuration model replaced with `appsettings.json`
- Logging configured with Serilog and ASP.NET Core hosting
- Razor Pages used for the web UI entry points
- Entity Framework Core package references aligned to version `8.0.0`

## Running the Application

From the solution root:

```bash
dotnet restore
dotnet build
dotnet run --project Website/Website.csproj
```

## Notes

Additional clean architecture decomposition can be introduced incrementally by splitting the existing business and data projects into dedicated Domain, Application, and Infrastructure projects.
