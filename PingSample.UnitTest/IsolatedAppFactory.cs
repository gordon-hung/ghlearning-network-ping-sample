using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PingSample.Controllers;

namespace PingSample.UnitTest;

/// <summary>
/// Hosts the real startup pipeline in memory. Everything that would leave the process is replaced by the caller.
/// </summary>
public sealed class IsolatedAppFactory(Action<IServiceCollection>? configureServices = null) : WebApplicationFactory<InfoController>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.ConfigureTestServices(services => configureServices?.Invoke(services));
}
