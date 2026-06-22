# ASP.NET Web Forms to .NET 8 Migration Analysis

This module is a business-layer class library used by a larger ASP.NET Web Forms application. The requested transformation was interpreted as producing an in-repository migration analysis artifact for the module because the primary objective requires a comprehensive migration report, while this module does not contain Web Forms UI files to directly migrate.

## Scope
- Module: `TIS.GSP.Business`
- Current framework: .NET Framework 4.8 class library used by ASP.NET Web Forms
- Target framework: .NET 8
- Rules source applied: `/studio-app/claude-workspace/versionUpgrade/62/_claude/upgrade-analysis-rules.json`

## Inventory Summary
- Web Forms pages in this module: 0
- User controls in this module: 0
- Master pages in this module: 0
- Global.asax in this module: 0
- Web.config in this module: 0
- Project files in this module: 1 (`TIS.GSP.Business.csproj`)
- Legacy package manifests in this module: 1 (`packages.config`)
- Legacy configuration files in this module: 1 (`App.config`)

## Key Migration Blockers Identified

### Critical
1. Legacy non-SDK project file targeting .NET Framework 4.8.
2. Entity Framework 6.1.3 package reference and EF6 runtime configuration.
3. `System.Web.RegularExpressions` dependency in project and source code.
4. Membership and role provider constants tied to `System.Web` providers.
5. EF6 migration bootstrap logic in `AppSetting.InitializeDataStore()`.

### High
1. `App.config` contains EF6-specific configuration that must move to `appsettings.json` and ASP.NET Core startup.
2. Business-layer settings and comments are tightly coupled to Web Forms concepts such as `web.config`, application path assumptions, and membership providers.
3. WPF assemblies (`PresentationCore`, `WindowsBase`, `System.Xaml`) indicate desktop-only dependencies that require compatibility validation for .NET 8.

### Medium
1. Path handling assumes Windows separators and executable names such as `convert.exe` and `ffmpeg.exe`.
2. Documentation/comments reference `HttpContext.Current`, browser capabilities, and Web Forms runtime behavior.
3. Legacy `packages.config` package management must be replaced with SDK-style `PackageReference`.

## Recommended Migration Direction
1. Convert the project to SDK-style and target `net8.0`.
2. Replace EF6 with EF Core 8 in a dedicated infrastructure layer.
3. Remove `System.Web` dependencies and replace HTML validation regex usage with `System.Text.RegularExpressions` or a modern HTML sanitizer.
4. Replace membership and role provider abstractions with ASP.NET Core Identity-compatible abstractions.
5. Move configuration from `App.config` and Web Forms assumptions to `appsettings.json` and options binding.
6. Separate Web-host-specific startup logic from the business library.

## Files Requiring Migration Work
- `TIS.GSP.Business.csproj`
- `packages.config`
- `App.config`
- `HtmlValidator.cs`
- `AppSetting.cs`
- `GlobalConstants.cs`
- `DbManager.cs`
- `HelperFunctions.cs`
- `MediaTemplateCollection.cs`
- Any dependent data-layer projects referenced by this module

## Notes
- No direct `.aspx`, `.ascx`, `.master`, `Global.asax`, or `Web.config` files exist inside this module.
- The parent solution contains Web Forms assets under `Website/`, so full migration complexity for the application remains high even though this module is a class library.
