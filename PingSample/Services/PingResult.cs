using System.Net;
using System.Net.NetworkInformation;

namespace PingSample.Services;

/// <summary>
/// The result of a single ICMP echo request.
/// </summary>
/// <param name="Address">The address of the host that sent the reply.</param>
/// <param name="BufferLength">The number of bytes received in the reply.</param>
/// <param name="RoundtripTime">The round-trip time in milliseconds.</param>
/// <param name="Ttl">The time-to-live of the reply packet, when available.</param>
/// <param name="Status">The status of the request.</param>
public sealed record PingResult(
	IPAddress Address,
	int BufferLength,
	long RoundtripTime,
	int? Ttl,
	IPStatus Status);
