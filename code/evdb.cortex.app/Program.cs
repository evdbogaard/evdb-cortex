using Evdb.Cortex.App;
using Evdb.Cortex.App.Agents;
using Evdb.Cortex.App.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
	Args = args,
	ContentRootPath = AppContext.BaseDirectory
});

builder.Services
	.AddModelChatClient(builder.Configuration)
	.AddHelloAgent();

builder.Services.AddSingleton<AppHost>();

using var host = builder.Build();
var appHost = host.Services.GetRequiredService<AppHost>();

await appHost.RunAsync();