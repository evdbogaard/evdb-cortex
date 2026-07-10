using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Evdb.Cortex.App;

internal sealed class AppHost(
	IConfiguration configuration,
	ILogger<AppHost> logger,
	[FromKeyedServices(Constants.Agents.Hello)] AIAgent helloAgent)
{
	private readonly IConfiguration _configuration = configuration;
	private readonly ILogger<AppHost> _logger = logger;
	private readonly AIAgent _helloAgent = helloAgent;

	public async Task RunAsync()
	{
		var appName = _configuration["App:Name"] ?? "Unknown";
		var mode = _configuration["App:Mode"] ?? "Unknown";

		_logger.LogInformation("Starting {AppName} in {Mode} mode.", appName, mode);

		var response = await _helloAgent.RunAsync("Hello");
		Console.WriteLine(response);
	}
}