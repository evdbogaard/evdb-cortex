using Azure.AI.OpenAI;
using Azure.Identity;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Evdb.Cortex.App.Extensions;

internal static class ServiceCollectionExtensions
{
	public static IServiceCollection AddModelChatClient(this IServiceCollection services, IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(configuration);

		var endpoint = configuration["Model:Endpoint"]
			?? throw new InvalidOperationException("Configuration key 'Model:Endpoint' is required.");
		var modelName = configuration["Model:Name"]
			?? throw new InvalidOperationException("Configuration key 'Model:Name' is required.");

		services.AddSingleton(
			_ => new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
				.GetChatClient(modelName)
				.AsIChatClient());

		return services;
	}
}
