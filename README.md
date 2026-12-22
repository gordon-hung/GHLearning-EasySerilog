# ghlearning-easyserilog

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-easyserilog/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-easyserilog/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-easyserilog) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-easyserilog/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-easyserilog)

**English** | [繁體中文](README.zh-TW.md)

## Purpose and scope

GHLearning-EasySerilog shows how to integrate **Serilog**, a structured logging library for .NET, with different outputs and monitoring systems. Each sample application demonstrates a different integration pattern.

## Sample applications

| Project | Sink |
|---|---|
| `GHLearning.EasySerilog.AppConsole` | Console (compact JSON formatting) |
| `GHLearning.EasySerilog.AppSeq` | Seq (`Serilog.Sinks.Seq`) |
| `GHLearning.EasySerilog.AppOpenTelemetry` | OpenTelemetry / OTLP (`Serilog.Sinks.OpenTelemetry`) |
| `GHLearning.EasySerilog.AppGoogleChat` | Google Chat alerts (`Serilog.Sinks.GoogleChat`) |
| `GHLearning.EasySerilog.WebApi` | All of the above combined, plus trace identifier enrichment |

Every app adds correlation IDs (`Serilog.Enrichers.CorrelationId`, `CustomCorrelationIdProvider`, `HandleCorrelationActionFilter`) and exception details (`Serilog.Exceptions`).

## Core concepts

1. **Structured logging** - logs carry semantic properties rather than plain text.
2. **Multiple sinks** - send log data to different outputs (console, files, specialised systems).
3. **Correlation ID tracking** - keep request context across service boundaries.
4. **Log enrichment** - add contextual information to each log entry.
5. **Monitoring integration** - connect logs to monitoring and alerting platforms.

## Correlation IDs

1. **Request tracing** - follow requests across distributed systems.
2. **Log correlation** - correlate logs from different services by ID.
3. **Debugging** - a unique identifier for each request chain simplifies troubleshooting.
4. **Distributed tracing** - integrates with the .NET `Activity` API for better observability.

When a client sends a correlation ID with its request, the system keeps and propagates it. Otherwise a new ID is generated, so every request is uniquely identifiable throughout its lifecycle.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download), plus Seq, an OTLP collector or a Google Chat webhook depending on the app (see [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)). Settings are in each project's `appsettings.json`.

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.EasySerilog.AppConsole
```

The tests need none of these services: every sink is redirected to the console and Sentry is turned off.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
