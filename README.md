# GalleryServer Modernized Solution

This solution has been migrated to .NET 8 with SDK-style projects and an ASP.NET Core Razor Pages web application.

## Projects
- `TIS.GSP.Business.Interfaces` - shared contracts
- `TIS.GSP.Business` - business logic
- `TIS.GSP.Data` - data access
- `TIS.GSP.Events` - event compatibility module updated for .NET 8
- `Website` - ASP.NET Core Razor Pages front end

## Migration Notes
- Legacy Web Forms artifacts were removed.
- Configuration now uses `appsettings.json`.
- Logging uses Serilog with ASP.NET Core integration.
- Entity Framework references were updated to EF Core 8 compatible packages where required.

## Build
```bash
dotnet build TIS.GSP.sln
```
