using Azure.AI.OpenAI;
using Azure.Identity;

using Evdb.Cortex.App;

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
	Args = args,
	ContentRootPath = AppContext.BaseDirectory
});

builder.Services.AddSingleton(sp =>
{
	var cfg = sp.GetRequiredService<IConfiguration>();
	return new AzureOpenAIClient(
			new Uri(cfg["Model:Endpoint"]!),
			new DefaultAzureCredential())
		.GetChatClient(cfg["Model:Name"]!)
		.AsIChatClient();
});

builder.Services.AddKeyedSingleton<AIAgent>(Constants.Agents.Hello, (sp, _) =>
	new ChatClientAgent(
		sp.GetRequiredService<IChatClient>(),
		instructions: "You are a friendly assistant. Keep your answers brief.",
		name: "HelloAgent"));

builder.Services.AddSingleton<AppHost>();

using var host = builder.Build();
var appHost = host.Services.GetRequiredService<AppHost>();

await appHost.RunAsync();