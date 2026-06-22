# Architecture

## Current Layering

The solution currently operates with a pragmatic layered architecture:

- **Presentation**: `Website`
- **Business Logic**: `TIS.GSP.Business`
- **Contracts**: `TIS.GSP.Business.Interfaces`
- **Data Access**: `TIS.GSP.Data`
- **Events**: `TIS.GSP.Events`

## Web Layer Responsibilities

The `Website` project is responsible for:

- ASP.NET Core startup and middleware configuration
- Razor Pages endpoints
- Static asset delivery
- Logging integration
- Error page handling

## Modernization Alignment

The migrated web layer follows .NET 8 conventions:

- SDK-style project file
- Minimal hosting in `Program.cs`
- Configuration through `appsettings.json`
- Structured logging through Serilog
- Razor Pages for UI composition

## Future Clean Architecture Path

A full clean architecture split can be achieved by introducing:

- `GalleryServer.Domain`
- `GalleryServer.Application`
- `GalleryServer.Infrastructure`
- `GalleryServer.Web`

The current migration keeps the existing solution structure stable while ensuring .NET 8 compatibility.
