# Scout System Monitor App

A lightweight system monitoring application built with C# (.NET Core) that periodically captures system metrics (CPU, RAM, Disk usage) and sends them to configured plugins, such as a file logger or external API endpoint.

---

## Features

- Real-time monitoring of:
  - CPU usage (%)
  - RAM usage (MB)
  - Disk usage (MB)
- Plugin-based architecture (easily extendable)
- Prebuilt plugins:
  - File logger (`FileLoggerPlugin`)
  - API sender (`ApiSenderPlugin`)
- Configurable interval and endpoint via `appsettings.json`

---

## Technologies

- .NET 6
- C#
- Dependency Injection
- Interfaces for plugin extensibility
- JSON serialization

## How to Build & Run
Prerequisites
.NET 6 SDK

Steps-
Clone the repo:
git clone https://github.com/Sanskriti-Saxena/SystemMonitorApp.git
cd SystemMonitorApp/ConsoleApp

Restore packages and build:
dotnet restore
dotnet build

Run the app:
dotnet run

## Design Decisions

Plugin Architecture: Decouples data collection from actions (e.g., logging, sending to API). This makes the system easily extensible.

SystemMetrics Abstraction: Unified data object shared across plugins.

Simple Timer Loop: No over-engineered scheduler; focuses on clarity and extensibility. 

## Challenges

CPU Usage Calculation: Accurately calculating CPU usage required sampling performance counters and introducing a brief delay, which made balancing precision and responsiveness a key challenge.
Plugin Integration: Designing a flexible plugin system that allows simultaneous logging to a file and sending data to an external API required careful interface abstraction and dependency injection setup.
VS Folder Permissions: While pushing to GitHub, permission errors in the .vs folder created version control issues. This was resolved by properly configuring .gitignore to exclude build and temp files.

