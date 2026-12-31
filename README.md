# PrjoectTrojan

A personal learning project for exploring Windows internals and networking in C# and C++.
Not intended for production or distribution — this is a private sandbox for study.

## What's here

| Project | Language | Purpose |
|---------|----------|---------|
| `netaservice/` | C# (.NET 10) | A Windows service built with [Topshelf](https://github.com/Topshelf/Topshelf). Learning how Windows services are hosted, installed, and started. Current behaviour just appends a timestamp to a local file once a second. |
| `keylogger/` | C++ | A native C++ project skeleton (precompiled headers, a stub `Add` function) used to experiment with building and calling native code. |

## netaservice

- `Program.cs` — hosts the service with Topshelf, running as LocalSystem.
- `serviceCode.cs` — the service body: a `System.Timers.Timer` that writes the current time to a text file.
- `installservice.cs` — checks whether the service is already registered and, if not, re-runs itself to install and start.

## Build

Open `netaservice.slnx` in Visual Studio, or build the .NET project directly:

```powershell
dotnet build netaservice/netaservice.csproj
```

The C++ project builds with the MSVC toolchain (v143 / Visual Studio 2022+).

## Notes

Build output (`bin/`, `obj/`, `.vs/`, compiled DLLs/EXEs) is excluded from version control via `.gitignore`.
