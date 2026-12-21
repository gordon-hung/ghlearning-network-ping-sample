using System.Net;

namespace PingSample.Services;

/// <summary>
/// Sends ICMP echo requests. Wraps <see cref="System.Net.NetworkInformation.Ping"/> so the controller can be unit tested.
/// </summary>
public interface IPingSender
{
	/// <summary>
	/// Sends an ICMP echo request to <paramref name="address"/>.
	/// </summary>
	/// <param name="address">The target address.</param>
	/// <param name="timeout">The maximum time to wait for a reply.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The reply, or <see langword="null"/> when no reply object was produced.</returns>
	Task<PingResult?> SendAsync(IPAddress address, TimeSpan timeout, CancellationToken cancellationToken);
}
