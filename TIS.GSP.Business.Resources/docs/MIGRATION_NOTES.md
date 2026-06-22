# Migration Notes

## What changed
- Upgraded `TIS.GSP.Business.Resources.csproj` to SDK-style format.
- Updated target framework from .NET Framework 4.8 to .NET 8.
- Preserved embedded `.resx` resources and image assets.
- Disabled automatic assembly info generation to retain existing assembly metadata.

## Compatibility fixes
- Removed legacy `ToolsVersion`, bootstrapper packages, and old build imports.
- Eliminated dependency on legacy project system metadata not supported by .NET 8.

## Remaining considerations
- Referencing projects must also be migrated to SDK-style .NET 8 to consume this assembly in a full solution build.
