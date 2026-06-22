# ASP.NET Web Forms to .NET 8 Migration Analysis

This document inventories the current Website module and records migration blockers identified from the supplied upgrade rules.

## Inventory Summary

- Web Forms pages (`.aspx`): 2
- User controls (`.ascx`): 38
- Master pages (`.master`): 0
- Code-behind files (`.aspx.cs` / `.ascx.cs`): 38
- Global application startup logic: implemented through `CodeFiles/HttpModule/GspHttpApplication.cs` and OWIN startup in `CodeFiles/Startup.cs`
- Configuration files: `web.config`, `packages.config`, `Website.csproj`

## Key Migration Blockers

### Critical
- `System.Web` and Web Forms runtime dependencies are used throughout the module.
- ASP.NET Web API 2 (`System.Web.Http`, `ApiController`, `MapHttpRoute`) is used for API endpoints.
- Entity Framework 6 and SQL Server Compact are configured in project and configuration files.
- Forms Authentication, Membership, Role Provider, and Session State are configured in `web.config` and used in code.
- OWIN/SystemWeb SignalR startup is used instead of ASP.NET Core hosting.

### High
- Custom HTTP module implementation (`IHttpModule`) and handler pipeline assumptions require middleware/endpoints redesign.
- Extensive `HttpContext.Current`, `Server.MapPath`, `Session`, and `Application` usage indicates broad ASP.NET Core incompatibility.
- Active Directory role provider inherits from `System.Web.Security.RoleProvider` and depends on `web.config` provider configuration.
- Web Forms page lifecycle and ViewState patterns are embedded in page and control classes.

### Medium
- Legacy client assets include Microsoft Ajax, Silverlight, and older jQuery ecosystem dependencies that should be modernized.
- Legacy project format (`ToolsVersion`, non-SDK web application project) must be replaced with SDK-style `net8.0` projects.

## Recommended Migration Path

1. Create a new SDK-style ASP.NET Core Web project targeting `net8.0`.
2. Replace Web Forms pages and controls with Razor Pages or MVC views/components.
3. Migrate Web API 2 controllers to ASP.NET Core controllers using endpoint routing.
4. Replace EF6 and SQL CE with EF Core 8 and SQL Server or SQLite.
5. Replace Membership/RoleProvider/Forms Authentication with ASP.NET Core Identity.
6. Replace `IHttpModule` and `.ashx` handlers with middleware and controller/minimal API endpoints.
7. Replace `HttpContext.Current` access with injected ASP.NET Core abstractions.

## Files Requiring Significant Change

- `Website.csproj`
- `web.config`
- `packages.config`
- `default.aspx`
- `CodeFiles/Startup.cs`
- `CodeFiles/HttpModule/GspHttpApplication.cs`
- `CodeFiles/Utils.cs`
- `CodeFiles/Gallery.cs`
- `CodeFiles/GalleryPage.cs`
- `CodeFiles/GalleryUserControl.cs`
- `CodeFiles/Controller/UserController.cs`
- `CodeFiles/Controller/RoleController.cs`
- `CodeFiles/Provider/ActiveDirectoryRoleProvider.cs`
- `CodeFiles/Api/*.cs`
- `gs/pages/**/*.ascx*`
- `gs/handler/*.ashx.cs`

## Notes

This file is intentionally documentation-only and does not attempt an in-place migration because the current module is fundamentally tied to ASP.NET Web Forms and .NET Framework-only APIs. A side-by-side rewrite to ASP.NET Core is required.
