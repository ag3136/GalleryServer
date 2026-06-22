# TIS.GSP.Business.Resources

## Overview
This project contains localized resources and static media assets used by the Gallery Server business layer.

## Migration Summary
- Migrated the project file from legacy .NET Framework format to SDK-style .NET 8.
- Removed legacy bootstrapper and old MSBuild configuration.
- Preserved satellite resource compilation for Dutch resources.
- Kept assembly metadata explicit through `Properties/AssemblyInfo.cs`.

## Build Notes
This project is now compatible with .NET 8 and can be referenced by other SDK-style projects.
