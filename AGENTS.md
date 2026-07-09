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
