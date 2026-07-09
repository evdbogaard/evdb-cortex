using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Evdb.Cortex.App;

internal sealed class AppHost(IConfiguration configuration, ILogger<AppHost> logger)
{
	private readonly IConfiguration _configuration = configuration;
	private readonly ILogger<AppHost> _logger = logger;

	public Task RunAsync()
	{
		var appName = _configuration["App:Name"] ?? "Unknown";
		var mode = _configuration["App:Mode"] ?? "Unknown";
		var greeting = _configuration["App:Greeting"] ?? "Hello";

		_logger.LogInformation("Starting {AppName} in {Mode} mode.", appName, mode);
		Console.WriteLine($"{greeting} ({appName})");

		return Task.CompletedTask;
	}
}