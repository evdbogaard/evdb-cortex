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
