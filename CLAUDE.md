# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Stack

ASP.NET MVC 5 (5.2.9) on **.NET Framework 4.7.2**, Entity Framework 6.5.1 (Code-First + Migrations), SQL Server Express (LocalDB), Razor views, Bootstrap 5.2.3 + jQuery 3.7. NuGet uses the legacy `packages.config` layout (packages restored to the solution-level `packages/` folder). This is not a `dotnet` SDK-style project — `dotnet build` / `dotnet run` will not work.

The solution is `VarzeaOnline.sln` at the repo root; the single web project lives under `VarzeaOnline/VarzeaOnline/`. The codebase, model property names, and user-visible strings are in **Portuguese (pt-BR)** — keep new code consistent with that.

## Build, run, migrate

Open `VarzeaOnline.sln` in Visual Studio 2022 and run with IIS Express (configured port 52740, see `VarzeaOnline.csproj:283`). From the command line:

```powershell
# Restore packages (legacy format — needs nuget.exe, not `dotnet restore`)
nuget restore VarzeaOnline.sln

# Build
msbuild VarzeaOnline.sln /p:Configuration=Debug

# EF6 migrations are run via Visual Studio's Package Manager Console:
Update-Database -ProjectName VarzeaOnline
Add-Migration <Name> -ProjectName VarzeaOnline
```

`AutomaticMigrationsEnabled = false` (`Migrations/Configuration.cs:13`) — schema changes always require an explicit `Add-Migration`. The Seed method in that file is idempotent (uses `AddOrUpdate`) and reseeds the `Times` catalog on every `Update-Database`.

There are **no automated tests** in the repo.

## Database

Connection string `CampeonatoConnection` in `Web.config:12-14` points at `.\SQLEXPRESS` / database `CampeonatoFifaDB` with Integrated Security. A local SQL Server (Express) instance is a hard prerequisite — there is no in-memory or SQLite fallback.

EF model conventions worth knowing (`Data/ApplicationDbContext.cs:23-41`):
- `OneToManyCascadeDeleteConvention` and `PluralizingTableNameConvention` are both **removed**. Table names match class names (singular).
- `Partida.JogadorCasa` and `Partida.JogadorFora` both point at `Jogador` and are configured with `WillCascadeOnDelete(false)` to avoid EF's "multiple cascade paths" error.
- Because cascade delete is disabled globally, `CampeonatoController.DeleteConfirmed` manually removes `Classificacoes` → `Partidas` → `Jogadores` before deleting a `Campeonato` (see `Controllers/CampeonatoController.cs:547-562`). Any new child entity of `Campeonato` must be deleted in that method too, or the delete will fail with an FK violation.

## Domain model

Entities live in `Models/` and form this graph:

```
Usuario ──< Campeonato ──< Jogador >── Time
                     │       │
                     ├──< Partida (JogadorCasa, JogadorFora)
                     └──< Classificacao >── Jogador
```

A `Campeonato` has a `TipoCampeonato` of either **"Pontos Corridos"** (round-robin) or **"Mata-Mata"** (single-elimination). A third option `"Fase de Grupos + Mata-Mata"` appears in the Create dropdown (`CampeonatoController.cs:572`) but **is not implemented** in `IniciarCampeonato` / `FinalizarRodada` — picking it currently does nothing on start.

`Campeonato.Status` is a string state machine driven by the controller:
`"Aguardando Jogadores"` → `"Pronto para Iniciar"` (when `Jogadores.Count == QuantidadeJogadores`) → `"Em Andamento"` (after `IniciarCampeonato`) → `"Finalizado"`.

## Tournament logic (`CampeonatoController`)

All bracket/fixture generation and standings updates are in `Controllers/CampeonatoController.cs`. There is no service layer — keep this in mind before extracting "just a helper."

- **`IniciarCampeonato` (line 196):** For Pontos Corridos, fixtures are generated with the circle method (one fixed player, rest rotate; bye added when odd). One `Classificacao` row is created per player. For Mata-Mata, players are shuffled with `new Random()` and paired sequentially; `TotalRodadas = log2(n)` — so `QuantidadeJogadores` **must be a power of two** for Mata-Mata to produce a clean bracket (the dropdown enforces 4/8/16/32, `CampeonatoController.cs:576`).
- **`FinalizarRodada` (line 345):** Validates that every `Partida` in the current round has `ResultadoRegistrado = true`, then either updates `Classificacao` (Pontos Corridos: 3/1/0 points) or builds the next knockout round from winners. **Mata-Mata ties currently advance the home player** (`CampeonatoController.cs:431`) — there is no penalty/replay path.
- **`AdicionarJogador` (line 119):** Enforces unique `Time` per `Campeonato` and respects `QuantidadeJogadores` as a hard cap.

## Auth

Forms Authentication, configured in `Web.config:25-27` with `loginUrl="~/Usuario/Login"`. `CampeonatoController` is `[Authorize]`-decorated and additionally checks `Session["UsuarioId"]` on `Index` — both are used because the controller relies on the user id, not just the authenticated identity name.

Passwords are stored as **SHA256 hex digests** computed by `UsuarioController.HashSHA256` (`Controllers/UsuarioController.cs:17-28`). There is no salt and no password reset flow. Important gotcha for local dev: the `Configuration.cs` seed inserts `admin@fifa.com` with `Senha = "123"` as **plaintext** — that account cannot log in through the form (the form hashes the input before comparing). To log in as admin you must either re-hash the seed password or register a new account via `/Usuario/Cadastro`.

Session keys used across the app: `Session["UsuarioId"]` (int, used by `CampeonatoController` to scope queries) and `Session["UsuarioLogado"]` (string name). Both are set in `Login` and `Cadastro` and cleared in `Logout`.
