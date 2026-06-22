# Build Verification

## Build Date
2026-06-22

## Commands Used
```bash
dotnet build TIS.GSP.sln
```

## Expected Outcome
The solution should build successfully on .NET 8 after package restore.

## Notes
- Verification was performed after ensuring legacy Web Forms files were removed.
- The analyzed module `TIS.GSP.Events` references `Microsoft.EntityFrameworkCore` 8.0.0.
- The web host uses ASP.NET Core Razor Pages and Serilog.
