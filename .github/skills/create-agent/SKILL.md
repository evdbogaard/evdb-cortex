---
name: create-agent
description: "Scaffold or modify an agent in evdb.cortex.app: keyed AIAgent registration, Constants key, shared IChatClient wiring, consumer injection, and verification. Use for: add an agent, new agent, create agent, wire an agent, register an agent."
---

# Skill: Create Agent

Use when adding a new agent to `code/evdb.cortex.app` or changing an existing one.

**`code/evdb.cortex.app/Agents/AGENTS.md` is the single source of truth** for the agent
file shape, keyed `AIAgent` registration, prompt placement, and model-backend rules. Read
it first and mirror the existing `HelloAgent`. This skill only sequences the work and points
at the cross-cutting files a folder-scoped convention can't cover (`Constants.cs`,
`Program.cs`, and the consumer in `AppHost.cs`).

## Workflow

1. **Clarify** the agent name, its purpose/instructions, and who consumes it.
2. **Read** `Agents/AGENTS.md` and open `Agents/HelloAgent.cs` as the reference.
3. **Constants** — add `internal const string <Name> = nameof(<Name>);` to `Constants.Agents`.
4. **Agent file** — create `Agents/<Name>Agent.cs` per the shape and prompt-placement rules
   in `Agents/AGENTS.md`.
5. **Compose** — chain `.Add<Name>Agent()` in `Program.cs` (composition only, no bodies).
6. **Consume** — inject with `[FromKeyedServices(Constants.Agents.<Name>)] AIAgent` and call
   `RunAsync(...)`.
7. **Verify** — run the build and style commands below.

## Gotchas beyond the folder rules

- Reuse the shared `IChatClient`. Only touch `Extensions/AddModelChatClient(...)` when an
  agent genuinely needs a different backend (register it as a **keyed** `IChatClient`).
- `AzureOpenAIClient` endpoints stay at the resource root — no `/openai/v1` (it 404s).
  `Model:Name` is the deployment name. Swapping backends should be config-only.

## Definition of done

Everything in the `Agents/AGENTS.md` checklist, plus a wired consumer call path, and a clean:

```bash
dotnet build evdb-cortex.slnx -nologo
dotnet format evdb-cortex.slnx style --verify-no-changes
```
