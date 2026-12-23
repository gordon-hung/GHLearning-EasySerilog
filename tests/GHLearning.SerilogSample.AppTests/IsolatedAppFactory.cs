using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

// Serilog, Sentry and the current directory are shared by the whole process.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace GHLearning.SerilogSample.AppTests;

/// <summary>
/// Hosts the startup pipeline of the app that contains <typeparamref name="TMarker"/> in memory. Every sink writes to
/// the console and Sentry is off, so no log reaches Seq, Google Chat, Sentry or an OpenTelemetry collector.
/// </summary>
public sealed class IsolatedAppFactory<TMarker>(string environment = "Development") : WebApplicationFactory<TMarker>
	where TMarker : class
{
	private const int MaxSinks = 4;

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder
			.UseEnvironment(environment)
			.UseSetting("Sentry:Dsn", string.Empty);
		for (var i = 0; i < MaxSinks; i++)
		{
			builder.UseSetting($"Serilog:WriteTo:{i}:Name", "Console");
		}
	}

	protected override IHost CreateHost(IHostBuilder builder)
	{
		// The WebApi project reads its Serilog settings from the current directory instead of the host configuration.
		var original = Directory.GetCurrentDirectory();
		Directory.SetCurrentDirectory(Path.Combine(AppContext.BaseDirectory, "isolated"));
		try
		{
			return base.CreateHost(builder);
		}
		finally
		{
			Directory.SetCurrentDirectory(original);
		}
	}
}
