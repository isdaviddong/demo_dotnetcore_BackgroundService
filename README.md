# demo_asp.netcore_backgroundServices

這是一個最簡單的 ASP.NET Core BackgroundService 範例。

程式啟動後會在背景持續執行 `SimpleWorker`，每隔固定秒數呼叫一次 `DoWork()`。

## 環境需求

- .NET SDK 10.0

## 如何執行

```bash
dotnet restore
dotnet run
```

執行後會在主控台看到類似以下訊息：

```text
info: SimpleWorker[0]
	Background job executed at: 2026-04-20T07:00:12.0000000+00:00
```

## 程式重點

- `SimpleWorker` 繼承 `BackgroundService`
- 在 `ExecuteAsync` 內透過 `while` 迴圈持續執行背景工作
- 實際要做的事獨立在 `DoWork()` method
- 使用 `Task.Delay(...)` 控制執行間隔

## 目前執行間隔

目前程式設定為每 `3` 秒執行一次：

```csharp
await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
```

如果你要改成每 `10` 秒，改為：

```csharp
await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
```