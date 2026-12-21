# ghlearning-network-ping-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-ping-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-ping-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-ping-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-ping-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-ping-sample)

**English** | [繁體中文](README.zh-TW.md)

An ASP.NET Core Web API that works like the `ping` command. It resolves a domain with DNS and then sends Internet Control Message Protocol (ICMP) echo requests to it, streaming one line per reply with the round-trip time and TTL.

`ping` verifies IP-level connectivity to another TCP/IP computer. It is the primary command used to troubleshoot connectivity, reachability and name resolution. If pinging an IP address works but pinging the computer name does not, you probably have a name resolution problem.

```sh
ping [/t] [/a] [/n <count>] [/l <size>] [/f] [/I <TTL>] [/v <TOS>] [/r <count>] [/s <count>] [{/j <hostlist> | /k <hostlist>}] [/w <timeout>] [/R] [/S <Srcaddr>] [/4] [/6] <targetname>
ping google.com
```

## Tech stack

- .NET 11 / ASP.NET Core Web API
- `System.Net.NetworkInformation.Ping` and DnsClient (`ILookupClient`)
- Swagger UI (Swashbuckle)
- xUnit and NSubstitute

## Project structure

| Project | Responsibility |
|---|---|
| `PingSample` | Web API. `PingController` resolves the domain and pings it `count` times. `Services/IPingSender` wraps `Ping` (implemented by `PingSender`) and returns a `PingResult`, so the controller can be tested. |
| `PingSample.UnitTest` | Unit tests for the controllers and for `PingSender` (pings the loopback address). |

## API

| Method | Route | Description |
|---|---|---|
| GET | `/ping/{domain}?queryType=A&count=4` | Streams `Reply from {address}: Bytes=.. Time=..ms TTL=..` for every request, or `Ping failed.`. Requests are one second apart. `{domain}` may be a host name or an IP address; an unresolvable host returns `Ping request could not find host {domain}.`. |
| GET | `/api/info` | Machine name, host name, host IP, environment, OS version and processor count. |
| GET | `/healthz` | Health check. |

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project PingSample
```

Open `/swagger` to try the API, or use `PingSample/PingSample.http`.

## Custom ping payloads on Linux

Source: [Breaking change: Custom ping payloads on Linux - .NET | Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/7.0/ping-custom-payload-linux)

- **Previous behavior:** the ping packet payload was silently ignored (not sent) on non-privileged Linux processes.
- **New behavior (since .NET 7):** a `PlatformNotSupportedException` is thrown if you send a custom ping payload from a non-privileged Linux process.
- **Recommended action:** if a payload is necessary, run the application as root or grant the `cap_net_raw` capability with `setcap`. Otherwise use a `Ping.SendPingAsync` overload without a custom payload, or pass an empty array. This sample sends no custom payload (`buffer: null`).

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
