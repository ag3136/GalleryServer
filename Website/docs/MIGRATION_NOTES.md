# Migration Notes

## What Was Migrated

- The website module was confirmed on ASP.NET Core with Razor Pages.
- Hosting was standardized on the .NET 8 minimal hosting model.
- Logging was standardized with Serilog.
- Configuration was standardized with `appsettings.json`.
- Package references were aligned with .NET 8 compatibility requirements.

## Key Differences From Web Forms

- No `System.Web` runtime model
- No `Global.asax`
- No `Web.config` runtime configuration
- No server controls or ViewState lifecycle
- Request handling is performed through Razor Pages and middleware

## Dependency Fixes Applied

- `Microsoft.EntityFrameworkCore` aligned to `8.0.0`
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` aligned to `8.0.0`
- Legacy ASP.NET shared framework package usage avoided in favor of SDK-based ASP.NET Core hosting

## Remaining Modernization Opportunities

- Split the existing business and data projects into explicit Domain, Application, and Infrastructure projects
- Introduce DTOs, validators, and repository abstractions where needed
- Add automated unit and integration test projects if not already present
