# ghlearning-network-ping-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-ping-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-ping-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-ping-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-ping-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-ping-sample)

[English](README.md) | **繁體中文**

模擬 `ping` 指令的 ASP.NET Core Web API。先用 DNS 解析網域，再發送網際網路控制訊息協定（ICMP）回應要求，每收到一個回覆就以串流回傳一行，包含往返時間與 TTL。

`ping` 用來驗證與另一台 TCP/IP 電腦之間的 IP 層連線，是排除連線、可達性與名稱解析問題的主要指令。如果 ping IP 位址成功、ping 電腦名稱卻失敗，通常是名稱解析出了問題。

```sh
ping [/t] [/a] [/n <count>] [/l <size>] [/f] [/I <TTL>] [/v <TOS>] [/r <count>] [/s <count>] [{/j <hostlist> | /k <hostlist>}] [/w <timeout>] [/R] [/S <Srcaddr>] [/4] [/6] <targetname>
ping google.com
```

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- `System.Net.NetworkInformation.Ping` 與 DnsClient（`ILookupClient`）
- Swagger UI（Swashbuckle）
- xUnit 與 NSubstitute

## 專案結構

| 專案 | 職責 |
|---|---|
| `PingSample` | Web API。`PingController` 解析網域後 ping `count` 次。`Services/IPingSender` 包裝 `Ping`（實作為 `PingSender`）並回傳 `PingResult`，讓 controller 可以測試。 |
| `PingSample.UnitTest` | Controller 與 `PingSender`（ping 本機迴路位址）的單元測試。 |

## API

| 方法 | 路由 | 說明 |
|---|---|---|
| GET | `/ping/{domain}?queryType=A&count=4` | 每次要求以串流回傳 `Reply from {address}: Bytes=.. Time=..ms TTL=..`，失敗時回傳 `Ping failed.`。每次要求間隔一秒。`{domain}` 可為主機名稱或 IP 位址；無法解析的主機回傳 `Ping request could not find host {domain}.`。 |
| GET | `/api/info` | 機器名稱、主機名稱、主機 IP、執行環境、作業系統版本與處理器數量。 |
| GET | `/healthz` | 健康檢查。 |

## 快速開始

先安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project PingSample
```

開啟 `/swagger` 試用 API，或使用 `PingSample/PingSample.http`。

## Linux 上的自訂 ping 承載資料

來源：[重大變更：Linux 上的自訂 ping 承載資料 - .NET | Microsoft Learn](https://learn.microsoft.com/zh-tw/dotnet/core/compatibility/networking/7.0/ping-custom-payload-linux)

- **先前行為：** 在非特權的 Linux 處理序中，ping 封包的承載資料會被默默忽略（不會送出）。
- **新行為（.NET 7 起）：** 在非特權的 Linux 處理序中送出自訂承載資料時，會擲回 `PlatformNotSupportedException`。
- **建議做法：** 若一定需要承載資料，請以 root 執行應用程式，或用 `setcap` 授予 `cap_net_raw` 權限；否則請改用不帶自訂承載資料的 `Ping.SendPingAsync` 多載，或傳入空陣列。本範例不送自訂承載資料（`buffer: null`）。

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
