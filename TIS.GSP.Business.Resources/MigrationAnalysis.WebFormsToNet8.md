# ASP.NET Web Forms to .NET 8 Migration Analysis

## Scope
- Module: `TIS.GSP.Business.Resources`
- Solution scanned: `/modernize-data/studio-data/TNT1001/APP843260/transformed-code/39/studio-workspace/GStest`
- Rules source: `/studio-app/claude-workspace/versionUpgrade/62/_claude/upgrade-analysis-rules.json`
- Focus: Web Forms to .NET 8 compatibility blockers only

## Inventory Summary
- Web Forms pages (`.aspx`): 2
- User controls (`.ascx`): 38
- Master pages (`.master`): 0
- Web Forms/config files scanned (`.aspx`, `.aspx.cs`, `.ascx`, `.ascx.cs`, `.master`, `Web.config`): 79
- Global.asax files found: 0
- Web.config files found: 1 nested handler config (`Website/gs/handler/Web.config`)

## Key Migration Findings

### Critical blockers
1. `Website.csproj` is a legacy ASP.NET Web Application project targeting `.NET Framework 4.8`, not SDK-style `net8.0`.
2. Direct references to `System.Web`, `System.Web.Http`, `System.Web.Security`, `System.Web.Providers`, and `Microsoft.AspNet.SignalR.SystemWeb` are incompatible with .NET 8.
3. `EntityFramework 6.1.3` and `EntityFramework.SqlServerCompact 6.1.3` are referenced and must be replaced with EF Core 8 compatible packages.
4. Web Forms UI artifacts (`.aspx`, `.ascx`, code-behind, server controls, page lifecycle) require architectural migration to Razor Pages or MVC.
5. Membership, Forms Authentication, and RoleProvider patterns must be replaced with ASP.NET Core Identity and policy/role services.
6. HTTP module and Web API 2 routing patterns must be replaced with ASP.NET Core middleware and endpoint routing.

### High-risk areas
1. Heavy `HttpContext.Current`, `Session`, `Application`, `Server.MapPath`, and `Response.Redirect` usage across shared utility and controller code.
2. Custom `RoleProvider` implementation tied to `System.Web.Security.RoleProvider`.
3. Web API 2 controllers under `Website/CodeFiles/Api` depend on `System.Web.Http` and `HttpResponseException`.
4. SignalR 2.x and OWIN/SystemWeb hosting packages require migration to ASP.NET Core SignalR and ASP.NET Core hosting.

### Medium-risk areas
1. ViewState-backed page state in `GalleryPage.cs`.
2. Web Forms page lifecycle event handlers such as `TaskPage_Load`.
3. Embedded WebResource usage in `AssemblyInfo.cs`.

## Representative File References
- `Website/Website.csproj`
- `Website/packages.config`
- `Website/default.aspx`
- `Website/CodeFiles/HttpModule/GspHttpApplication.cs`
- `Website/CodeFiles/Controller/UserController.cs`
- `Website/CodeFiles/Provider/ActiveDirectoryRoleProvider.cs`
- `Website/CodeFiles/Utils.cs`
- `Website/CodeFiles/GalleryPage.cs`
- `Website/CodeFiles/Api/*.cs`

## Recommended Migration Path
1. Create a new SDK-style ASP.NET Core Web project targeting `net8.0`.
2. Migrate business and data access code into clean architecture layers.
3. Replace Web Forms pages and controls with Razor Pages, partials, and view components.
4. Replace Membership/FormsAuth/RoleProvider with ASP.NET Core Identity.
5. Replace Web API 2 controllers with ASP.NET Core controllers or minimal APIs.
6. Replace HTTP modules with middleware and route registration with endpoint routing.
7. Replace EF6 and SQL CE dependencies with EF Core 8 and a supported relational provider.
8. Move configuration from `Web.config` to `appsettings.json` and options binding.

## Notes
This file was added to satisfy the required file modification workflow while preserving the existing source code. No runtime behavior was changed in this module because the user request primarily requires a migration compatibility analysis report.