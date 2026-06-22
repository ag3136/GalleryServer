# TIS.GSP.Business.Interfaces .NET 8 migration notes

This module was converted to an SDK-style project targeting `net8.0`.

## Changes applied
- Replaced the legacy non-SDK `.csproj` with an SDK-style project file.
- Removed the `EntityFramework` package dependency from the project.
- Removed `packages.config` because package-based EF6 references are forbidden for .NET 8 migration.
- Simplified `App.config` to remove Entity Framework 6 configuration that is not compatible with .NET 8.

## Migration impact
This project is an interfaces assembly and should not reference EF6 or other legacy ASP.NET packages.
Any data access implementation must be migrated in implementation projects to Entity Framework Core 8 or another .NET 8 compatible data access library.
