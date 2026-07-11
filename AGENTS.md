# AGENTS.md

This file defines basic rules for agents working in this repository.

## Repository scope

- Applies to the full repository unless a deeper `AGENTS.md` overrides it.

## Project overview

- Solution file: `evdb-cortex.slnx`
- Current app: `code/evdb.cortex.app` (`net10.0`, console app)
- Startup pattern uses .NET Generic Host in `Program.cs`.

## Startup and lifecycle conventions

- Keep host bootstrapping in `Program.cs`:
  - Build host with `Host.CreateApplicationBuilder(...)`
  - Register services through `builder.Services`
  - Resolve app lifecycle entry with `GetRequiredService<AppHost>()`
- Keep lifecycle logic in `AppHost`.
- `AppHost.RunAsync` should return `Task`.

## Configuration conventions

- Use `appsettings.json` as the default config file.
- Do not replace Generic Host default configuration loading with manual config wiring unless explicitly requested.
- Keep `appsettings.json` copied to output.

## Agent framework conventions

- Use **Microsoft Agent Framework** for agent-based functionality.
- Prefer **`AIAgent` registered through DI** over custom wrapper interfaces/classes unless an agent needs a domain-specific API beyond `RunAsync(...)`.
- Register multiple agents as **keyed services**.
- Prefer a **shared `IChatClient`** when agents use the same model endpoint/configuration. If agents later need different models or providers, promote `IChatClient` registrations to keyed services as well.
- Keep agent composition in `Program.cs` (for example, calling `builder.Services.AddHelloAgent()`), while registration implementation can live in dedicated service-collection extension classes.
- Resolve agents in `AppHost` or other DI-managed services.
- Prefer **provider-agnostic chat-client wiring** where possible so model backends can be swapped through configuration without changing agent code.

## Constants conventions

- Use the shared `Constants` file for agent keys and other reusable constant strings.
- Do not duplicate well-known string literals across registrations, configuration lookups, and consumers.
- Add new nested groupings in `Constants` when introducing related constants to keep names organized.

## Model connectivity conventions

- Use the `Model` configuration section for model connectivity settings.
- When using `AzureOpenAIClient`, configure the **resource root endpoint only** (for example `https://my-resource.services.ai.azure.com/`) and do **not** include `/openai/v1` in configuration.
- Use `DefaultAzureCredential` for Azure-hosted model access unless a change explicitly requires a different authentication mechanism.

## C# style conventions

- Prefer primary constructors for DI-driven classes where possible.
- Follow `.editorconfig` settings.

## Validation commands

- Build: `dotnet build evdb-cortex.slnx -nologo`
- Style gate:  
  `dotnet format evdb-cortex.slnx style --verify-no-changes`

## Change discipline

- Keep changes focused on the request.
- Do not make unrelated refactors.
- If a convention needs to change, update this file in the same change.
