using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CorrelationId;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.SerilogSample.AppTests;

/// <summary>
/// The five apps only differ in their Serilog sinks, so they share the same tests.
/// </summary>
public abstract class AppTests<TMarker> where TMarker : class
{
	[Fact]
	public async Task WeatherForecast_Returns_Five_Days()
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();

		var forecasts = await client.GetFromJsonAsync<JsonElement[]>("/weatherforecast");

		Assert.Equal(5, forecasts!.Length);
		Assert.All(forecasts, x =>
		{
			var celsius = x.GetProperty("temperatureC").GetInt32();
			Assert.InRange(celsius, -20, 54);
			Assert.Equal(32 + (int)(celsius / 0.5556), x.GetProperty("temperatureF").GetInt32());
			Assert.NotNull(x.GetProperty("summary").GetString());
		});
	}

	[Fact]
	public async Task Response_Carries_Given_Correlation_Id()
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();
		client.DefaultRequestHeaders.Add(CorrelationIdOptions.DefaultHeader, "my-correlation-id");

		using var response = await client.GetAsync("/weatherforecast");

		Assert.Equal("my-correlation-id", Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)));
	}

	[Fact]
	public async Task Response_Carries_New_Correlation_Id_When_Missing()
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/weatherforecast");

		Assert.True(Guid.TryParse(Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)), out _));
	}

	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.OK)]
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory<TMarker>(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}

	[Fact]
	public void Every_Sink_Is_Redirected_To_Console()
	{
		using var factory = new IsolatedAppFactory<TMarker>();

		var sinks = factory.Services.GetRequiredService<IConfiguration>().GetSection("Serilog:WriteTo").GetChildren();

		Assert.All(sinks, x => Assert.Equal("Console", x["Name"]));
		Assert.False(SentrySdk.IsEnabled);
	}
}

public sealed class AppConsoleTests : AppTests<AppConsole.WeatherForecast>;

public sealed class AppGoogleChatTests : AppTests<AppGoogleChat.WeatherForecast>;

public sealed class AppOpenTelemetryTests : AppTests<AppOpenTelemetry.WeatherForecast>;

public sealed class AppSeqTests : AppTests<AppSeq.WeatherForecast>;

public sealed class WebApiTests : AppTests<WebApi.WeatherForecast>;
