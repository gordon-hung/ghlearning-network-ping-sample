using System.Net;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using DnsClient;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using PingSample.Services;

namespace PingSample.UnitTest;

public class StartupTests
{
	[Fact]
	public async Task Healthz_ReturnsHealthy()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/healthz"));
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoint()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var document = await client.GetStringAsync("/swagger/v1/swagger.json");

		Assert.Contains("/Ping/{domain}", document, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Ping_UsesTheRegisteredSender()
	{
		var sender = Substitute.For<IPingSender>();
		sender.SendAsync(Arg.Any<IPAddress>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new PingResult(IPAddress.Parse("192.0.2.1"), 32, 7, 64, IPStatus.Success));
		await using var factory = new IsolatedAppFactory(services => services
			.AddSingleton(sender)
			.AddSingleton(Substitute.For<ILookupClient>()));
		using var client = factory.CreateClient();

		var lines = await client.GetFromJsonAsync<string[]>("/ping/192.0.2.1?count=1");

		Assert.Equal(["Reply from 192.0.2.1: Bytes=32 Time=7ms TTL=64"], lines!);
		await sender.Received(1).SendAsync(IPAddress.Parse("192.0.2.1"), TimeSpan.FromSeconds(5), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task Services_ResolveToTheRealImplementations()
	{
		await using var factory = new IsolatedAppFactory();
		using var scope = factory.Services.CreateScope();

		Assert.IsType<PingSender>(scope.ServiceProvider.GetRequiredService<IPingSender>());
	}
}
