# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **sample-quartz-dashboard**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/sample-quartz-dashboard`
- Solution: `SampleQuartzDashboard.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `SampleQuartzDashboard.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/SampleQuartzDashboard.Application/SampleQuartzDashboard.Application.csproj` (library/app)
  - `src/SampleQuartzDashboard.Core/SampleQuartzDashboard.Core.csproj` (library/app)
  - `src/SampleQuartzDashboard.Infrastructure/SampleQuartzDashboard.Infrastructure.csproj` (library/app)
  - `src/SampleQuartzDashboard.SharedKernel/SampleQuartzDashboard.SharedKernel.csproj` (library/app)
  - `src/SampleQuartzDashboard.Web/SampleQuartzDashboard.Web.csproj` (web)
  - `test/SampleQuartzDashboard.ApplicationTest/SampleQuartzDashboard.ApplicationTest.csproj` (tests)
  - `test/SampleQuartzDashboard.InfrastructureTest/SampleQuartzDashboard.InfrastructureTest.csproj` (tests)
  - `test/SampleQuartzDashboard.WebTest/SampleQuartzDashboard.WebTest.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real MongoDB server or persistent Quartz job store, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/build.yml`, `.github/workflows/coverage.yml`, `.github/workflows/osv-scanner.yml`, `.github/workflows/sonarcloud.yml`. The OSV-Scanner workflow generates `packages.lock.json` during the run so that transitive packages are scanned; do not commit that file. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- **MediatR is pinned to 12.x**, the last Apache-2.0 release. Do not upgrade to 13+ (commercial licence).
- **Quartz is pinned to 3.x.** Quartz 4 is not yet supported by the dashboard and OpenTelemetry integrations used here.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
