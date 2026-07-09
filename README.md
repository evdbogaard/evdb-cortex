# EVDB Cortex

EVDB Cortex is a personal AI assistant focused on helping plan workdays (and weekend personal-project days) by combining signals from email, GitHub, and Microsoft Graph (To Do and Calendar).

## Vision

The assistant should help answer questions like:

- What should I focus on first today?
- Which PRs or work items need attention now?
- What is realistically possible in the available calendar blocks?

## Core Data Signals

- Email context (priority and follow-ups)
- GitHub status (work items, PRs, notifications)
- Microsoft Graph:
  - To Do items
  - Calendar events

## Tech Stack

- C# / .NET (latest current SDK)
- Microsoft Agents Framework (latest version) for orchestration
- Pluggable model backends (selected by configuration):
  - Local-running models
  - Azure AI Foundry-hosted models

## Secrets Management (User Secrets)

For local development, secrets are stored with **.NET User Secrets** (not in source control).

Initialize User Secrets for the app project (one-time):

```bash
dotnet user-secrets init --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
```

Set secrets (examples):

```bash
dotnet user-secrets set "AzureAiFoundry:Endpoint" "https://<your-endpoint>.openai.azure.com/" --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
dotnet user-secrets set "AzureAiFoundry:ApiKey" "<your-api-key>" --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
dotnet user-secrets set "MicrosoftGraph:ClientId" "<your-client-id>" --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
```

Useful commands:

```bash
dotnet user-secrets list --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
dotnet user-secrets remove "AzureAiFoundry:ApiKey" --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
dotnet user-secrets clear --project .\code\evdb.cortex.app\evdb.cortex.app.csproj
```

## Application Shape and Evolution

- **V1:** Console app (text output)
- **Next:** Dedicated UI
- **Later:** Animated avatar + spoken output

Core planning and decision logic should remain decoupled from presentation so UI changes do not require core rewrites.

## Persona System

Personality is configurable and swappable.

- Default flavor: Warhammer 40K Tech-Priest
- Other personas can be added (for example pirate captain or neutral default)
- Persona behavior should come from JSON files in a `personas/` folder and be injected as prompt/context
- Do not hardcode a specific theme into core logic

## Naming Conventions

- Repository: `evdb-cortex` (lowercase-hyphen)
- .NET assemblies/namespaces: `Evdb.Cortex.*`
- Solution naming target: `Evdb.Cortex.sln`

## Current Repository Status

- Current app project: `code/evdb.cortex.app`
- Current startup uses .NET Generic Host + DI via `Program.cs`
- `AppHost` is the application lifecycle entry

## Next Steps (TODO)

- [ ] Add Microsoft Agents Framework and register an agent through DI, run it from `AppHost.RunAsync`
- [ ] Add a console input loop in `AppHost.RunAsync` that reads user input, sends it to the agent, and exits cleanly on a quit command (for example `exit` or `quit`)
- [ ] Add strongly typed options classes for configuration sections and bind them via DI
- [ ] Add initial Microsoft Graph integration skeleton (auth + To Do + Calendar client abstractions)
- [ ] Add GitHub signal integration abstraction (work items, PRs, notifications)
- [ ] Add persona loading from `personas/*.json` and inject persona prompt context
- [ ] Add model provider abstraction with swappable local and Azure AI Foundry implementations
- [ ] Add tests for startup/config wiring and `AppHost` lifecycle behavior
