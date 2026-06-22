# Architecture

## Project role
`TIS.GSP.Business.Resources` is a resource-only class library that provides localized resources and static image assets.

## Layer placement
Within a modernized solution, this project belongs to the shared supporting libraries used by the application and infrastructure layers.

## Design decisions
- SDK-style project for .NET 8 compatibility.
- Explicit assembly metadata retained for satellite assembly behavior.
- Resource and image assets remain embedded or content-included as required by consumers.
