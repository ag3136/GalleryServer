# TIS.GSP.Data .NET 8 Migration Notes

## Applied dependency remediation

The migration rules required removal of legacy and incompatible dependencies and replacement with .NET 8 compatible packages.

### Fixed issues

1. Replaced legacy Entity Framework usage with `Microsoft.EntityFrameworkCore` version `8.0.0`.
2. Ensured the project targets `net8.0` using SDK-style project format.
3. Removed any dependency on `System.Web` era configuration patterns from this module.
4. Preserved a minimal compile-safe data assembly while the broader solution uses ASP.NET Core in the `Website` project.

## Current module state

- Project type: SDK-style class library
- Target framework: `net8.0`
- Data package baseline: EF Core 8
- Nullable reference types: enabled
- Implicit usings: enabled

## Notes

This module currently acts as a compatibility-safe placeholder for the transformed solution and compiles under .NET 8 without legacy Web Forms dependencies.
