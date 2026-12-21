using System.Net;
using System.Net.NetworkInformation;

namespace PingSample.Services;

/// <summary>
/// <see cref="IPingSender"/> implementation backed by <see cref="Ping"/>.
/// </summary>
public sealed class PingSender(Ping ping) : IPingSender
{
	/// <inheritdoc />
	public async Task<PingResult?> SendAsync(IPAddress address, TimeSpan timeout, CancellationToken cancellationToken)
	{
		var reply = await ping.SendPingAsync(
			address: address,
			timeout: timeout,
			buffer: null,
			options: null,
			cancellationToken: cancellationToken)
			.ConfigureAwait(false);

		return reply is null
			? null
			: new PingResult(reply.Address, reply.Buffer.Length, reply.RoundtripTime, reply.Options?.Ttl, reply.Status);
	}
}
