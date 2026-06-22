# TIS.GSP.Events Web Forms to .NET 8 Migration Analysis

## Scope
This report documents migration blockers for the `TIS.GSP.Events` module when moving from ASP.NET Web Forms / .NET Framework 4.8 to .NET 8.

## Inventory
- Web Forms pages in module: 0
- User controls in module: 0
- Master pages in module: 0
- Global.asax in module: 0
- Web.config in module: 0
- App.config files in module: 1
- Project files in module: 1
- Package manifests in module: 1
- C# source files analyzed in module: 4 primary files plus generated resources

## Findings

### Critical
1. **Entity Framework 6 package reference is incompatible with .NET 8**
   - File: `TIS.GSP.Events/packages.config:3`
   - Evidence: `EntityFramework` version `6.1.3`
   - Impact: EF6 is forbidden by the migration rules and must be replaced with EF Core 8 or removed from this module.
   - Recommendation: Replace EF6 dependencies with `Microsoft.EntityFrameworkCore` packages in the data layer and remove EF6-specific exception handling from this module.

2. **Legacy non-SDK project file targets .NET Framework 4.8**
   - File: `TIS.GSP.Events/TIS.GSP.Events.csproj:2-35`
   - Evidence: legacy MSBuild format with `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`
   - Impact: Cannot be used directly in .NET 8. Requires SDK-style conversion.
   - Recommendation: Convert to SDK-style project and target `net8.0`.

3. **System.Web reference is present**
   - File: `TIS.GSP.Events/TIS.GSP.Events.csproj:80`
   - Evidence: `<Reference Include="System.Web" />`
   - Impact: `System.Web` is unavailable in .NET 8.
   - Recommendation: Replace with ASP.NET Core abstractions such as `IHttpContextAccessor`, `HttpContext`, and `System.Net.WebUtility`.

4. **Direct HttpContext.Current usage**
   - File: `TIS.GSP.Events/Event.cs:637-679`
   - Evidence: `HttpContext.Current.Request`, `HttpContext.Current.Session`
   - Impact: `HttpContext.Current` does not exist in ASP.NET Core.
   - Recommendation: Refactor event capture to accept a request context abstraction populated by ASP.NET Core middleware or services.

5. **HttpUtility.HtmlEncode usage from System.Web**
   - File: `TIS.GSP.Events/Event.cs:724`
   - Evidence: `HttpUtility.HtmlEncode(str)`
   - Impact: Depends on `System.Web`.
   - Recommendation: Replace with `System.Net.WebUtility.HtmlEncode`.

6. **App.config contains Entity Framework 6 configuration**
   - File: `TIS.GSP.Events/App.config:3-23`
   - Evidence: `entityFramework` section, binding redirects, EF provider configuration
   - Impact: Not valid for ASP.NET Core / .NET 8 configuration model.
   - Recommendation: Move configuration to `appsettings.json` and EF Core registration in `Program.cs`.

### High
7. **DbEntityValidationException dependency**
   - File: `TIS.GSP.Events/Event.cs:5,344-359`
   - Evidence: `using System.Data.Entity.Validation;` and `DbEntityValidationException`
   - Impact: EF6 validation exception type is unavailable in EF Core.
   - Recommendation: Replace with validation pipeline handling using FluentValidation, data annotations, or `DbUpdateException` analysis.

8. **SmtpClient-based email flow tied to legacy configuration assumptions**
   - File: `TIS.GSP.Events/EventController.cs:504-571`
   - Evidence: comments and logic assume SMTP settings may come from `web.config`
   - Impact: Configuration model changes in .NET 8; `SmtpClient` is legacy and often replaced with external mail services or MailKit.
   - Recommendation: Move SMTP settings to options bound from `appsettings.json` and abstract email sending behind an interface.

9. **Tight coupling to repository implementations and static controller pattern**
   - File: `TIS.GSP.Events/EventController.cs`
   - Evidence: direct `new EventRepository()` and `new GalleryRepository()` calls in static methods
   - Impact: Prevents clean DI-based migration to ASP.NET Core.
   - Recommendation: Introduce interfaces and inject repositories/services through constructors.

### Medium
10. **Session capture logic assumes classic ASP.NET session enumeration**
    - File: `TIS.GSP.Events/Event.cs:670-676`
    - Evidence: iterates `HttpContext.Current.Session`
    - Impact: ASP.NET Core session API differs and is not enumerable in the same way.
    - Recommendation: Replace with explicit session keys or a custom request snapshot model.

11. **Comments and exception text reference web.config**
    - File: `TIS.GSP.Events/EventController.cs:504,554,562`; `TIS.GSP.Events/CustomExceptions.cs:1671,1700-1719`
    - Impact: Documentation and diagnostics are outdated for .NET 8.
    - Recommendation: Update references to `appsettings.json` and ASP.NET Core configuration.

12. **DataTable XML serialization for event metadata**
    - File: `TIS.GSP.Events/EventController.cs:173-224`
    - Evidence: `DataTable`, `XmlSerializer`
    - Impact: Works on .NET 8 but is a legacy pattern that increases migration complexity.
    - Recommendation: Replace with JSON serialization using `System.Text.Json`.

## Migration Path Recommendations
1. Convert `TIS.GSP.Events.csproj` to SDK-style `net8.0`.
2. Remove EF6 package and references from this module.
3. Replace `System.Web` APIs with ASP.NET Core abstractions.
4. Introduce an `IRequestEventContext` model to capture URL, form, cookies, session, and server variables outside the entity.
5. Replace `HttpUtility.HtmlEncode` with `WebUtility.HtmlEncode`.
6. Move SMTP and application settings to `appsettings.json` and bind with options.
7. Refactor static controller methods into DI-friendly services.
8. Replace XML/DataTable serialization with JSON.

## Files Requiring Changes During Migration
- `TIS.GSP.Events/TIS.GSP.Events.csproj`
- `TIS.GSP.Events/packages.config`
- `TIS.GSP.Events/App.config`
- `TIS.GSP.Events/Event.cs`
- `TIS.GSP.Events/EventController.cs`
- `TIS.GSP.Events/CustomExceptions.cs`

## Example Modernization Patterns

### Replace HttpUtility
```csharp
using System.Net;

var encoded = WebUtility.HtmlEncode(value)?.Replace("\r\n", "<br />");
```

### Replace HttpContext.Current capture with abstraction
```csharp
public sealed class RequestEventContext
{
    public string Url { get; init; } = string.Empty;
    public IReadOnlyList<KeyValuePair<string, string>> FormVariables { get; init; } = [];
    public IReadOnlyList<KeyValuePair<string, string>> Cookies { get; init; } = [];
    public IReadOnlyList<KeyValuePair<string, string>> SessionVariables { get; init; } = [];
    public IReadOnlyList<KeyValuePair<string, string>> ServerVariables { get; init; } = [];
}
```

### Replace App.config / web.config SMTP assumptions
```csharp
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
```
