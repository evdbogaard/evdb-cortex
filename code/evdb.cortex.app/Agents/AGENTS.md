# AGENTS.md — Agents

Scoped conventions for `code/evdb.cortex.app/Agents/`. These rules refine the
root `AGENTS.md` and win where they overlap.

## What belongs in this folder

- One file per agent, named after the agent: `Agents/<Name>Agent.cs`.
- Nothing else. Shared model/chat-client wiring lives in `Extensions/`, not here.

## Agent file shape

Each agent is a single `internal static` class that owns both its definition and
its registration extension method. Mirror `HelloAgent.cs`:

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace Evdb.Cortex.App.Agents;

internal static class HelloAgent
{
	private const string AgentName = "HelloAgent";
	private const string AgentInstructions = "You are a friendly assistant. Keep your answers brief.";

	public static IServiceCollection AddHelloAgent(this IServiceCollection services)
	{
		services.AddKeyedSingleton<AIAgent>(
			Constants.Agents.Hello,
			static (sp, _) =>
				new ChatClientAgent(
					sp.GetRequiredService<IChatClient>(),
					instructions: AgentInstructions,
					name: AgentName));

		return services;
	}
}
```

## Rules

- Register agents as **keyed** `AIAgent` singletons; the key is a `Constants.Agents.*`
  value, never an inline string literal.
- Use a **`static` factory lambda** so it doesn't capture surrounding state.
- Resolve the shared `IChatClient` from DI (`sp.GetRequiredService<IChatClient>()`).
  Do **not** construct `AzureOpenAIClient` or credentials inside an agent.
- Return `IServiceCollection` so registrations chain in `Program.cs`.
- Keep the `AddXAgent` extension method as the **only** public surface. Prefer the
  framework's `AIAgent` / `ChatClientAgent` over custom wrapper interfaces unless an
  agent genuinely needs a domain-specific API beyond `RunAsync(...)`.

## Prompt/instructions

- Short instructions: a `private const string` in the agent class (as above).
- Long instructions: an embedded `Agents/<Name>Agent.instructions.txt`, loaded in the
  factory. Keep large prompts out of C# string literals so they stay readable and diffable.

## Model backend

- All agents share one `IChatClient` registered by `AddModelChatClient(...)`.
- Only introduce a per-agent chat client if that agent needs a different model or
  provider — and do it as a **keyed** `IChatClient`, resolved by the same agent key.

## Adding a new agent (checklist)

1. Add a key to `Constants.Agents`.
2. Create `Agents/<Name>Agent.cs` following the shape above.
3. Chain `.Add<Name>Agent()` in `Program.cs`.
4. Inject it where needed with `[FromKeyedServices(Constants.Agents.<Name>)] AIAgent`.
5. `dotnet build evdb-cortex.slnx -nologo` and
   `dotnet format evdb-cortex.slnx style --verify-no-changes`.
