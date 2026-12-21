using System.Net;
using System.Net.NetworkInformation;

using DnsClient;
using DnsClient.Protocol;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using PingSample.Controllers;
using PingSample.Services;

namespace PingSample.UnitTest.Controllers;

public class PingControllerTests
{
	private static PingController CreateController() => new()
	{
		ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
	};

	private static ILookupClient CreateLookupClient(params string[] ips)
	{
		var answers = ips
			.Select(ip => (DnsResourceRecord)new ARecord(
				new ResourceRecordInfo("example.com.", ResourceRecordType.A, QueryClass.IN, 300, 4),
				IPAddress.Parse(ip)))
			.ToArray();

		var response = Substitute.For<IDnsQueryResponse>();
		response.Answers.Returns(answers);

		var lookupClient = Substitute.For<ILookupClient>();
		lookupClient
			.QueryAsync(Arg.Any<string>(), Arg.Any<QueryType>(), Arg.Any<QueryClass>(), Arg.Any<CancellationToken>())
			.Returns(response);
		return lookupClient;
	}

	private static async Task<List<string>> ToListAsync(IAsyncEnumerable<string> source)
	{
		var list = new List<string>();
		await foreach (var item in source)
		{
			list.Add(item);
		}
		return list;
	}

	[Fact]
	public async Task GetPingAsync_SendsCountRequestsToResolvedAddress()
	{
		var lookupClient = CreateLookupClient("10.0.0.1");
		var pingSender = Substitute.For<IPingSender>();
		pingSender
			.SendAsync(Arg.Any<IPAddress>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new PingResult(IPAddress.Parse("10.0.0.1"), 32, 12, 57, IPStatus.Success));

		var result = await ToListAsync(CreateController().GetPingAsync(lookupClient, pingSender, "example.com", "A", count: 2));

		Assert.Equal(
			["Reply from 10.0.0.1: Bytes=32 Time=12ms TTL=57", "Reply from 10.0.0.1: Bytes=32 Time=12ms TTL=57"],
			result);
		await pingSender.Received(2).SendAsync(IPAddress.Parse("10.0.0.1"), TimeSpan.FromSeconds(5), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetPingAsync_WhenNoReply_ReturnsPingFailed()
	{
		var lookupClient = CreateLookupClient("10.0.0.1");
		var pingSender = Substitute.For<IPingSender>();
		pingSender
			.SendAsync(Arg.Any<IPAddress>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns((PingResult?)null);

		var result = await ToListAsync(CreateController().GetPingAsync(lookupClient, pingSender, "example.com", "A", count: 1));

		Assert.Equal(["Ping failed."], result);
	}

	[Fact]
	public async Task GetPingAsync_WhenDomainHasNoARecord_ReturnsCouldNotFindHost()
	{
		var lookupClient = CreateLookupClient();
		var pingSender = Substitute.For<IPingSender>();

		var result = await ToListAsync(CreateController().GetPingAsync(lookupClient, pingSender, "missing.example", "A", count: 1));

		Assert.Equal(["Ping request could not find host missing.example."], result);
		await pingSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default, default);
	}

	[Fact]
	public async Task GetPingAsync_WithIpAddress_PingsItWithoutDnsLookup()
	{
		var lookupClient = CreateLookupClient();
		var pingSender = Substitute.For<IPingSender>();
		pingSender
			.SendAsync(Arg.Any<IPAddress>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new PingResult(IPAddress.Loopback, 32, 0, 128, IPStatus.Success));

		var result = await ToListAsync(CreateController().GetPingAsync(lookupClient, pingSender, "127.0.0.1", "A", count: 1));

		Assert.Equal(["Reply from 127.0.0.1: Bytes=32 Time=0ms TTL=128"], result);
		await pingSender.Received(1).SendAsync(IPAddress.Loopback, TimeSpan.FromSeconds(5), Arg.Any<CancellationToken>());
		await lookupClient.DidNotReceiveWithAnyArgs().QueryAsync(default!, default, default, default);
	}
}
