using System.Net;
using System.Net.NetworkInformation;

using PingSample.Services;

namespace PingSample.UnitTest.Services;

public class PingSenderTests
{
	[Fact]
	public async Task SendAsync_ToLoopback_ReturnsSuccessfulReply()
	{
		using var ping = new Ping();
		var sender = new PingSender(ping);

		var result = await sender.SendAsync(IPAddress.Loopback, TimeSpan.FromSeconds(5), CancellationToken.None);

		Assert.NotNull(result);
		Assert.Equal(IPStatus.Success, result.Status);
		Assert.Equal(IPAddress.Loopback, result.Address);
	}
}
