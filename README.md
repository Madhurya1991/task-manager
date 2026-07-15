# Task Manager

A full-stack to-do task manager: an ASP.NET Core Web API backend backed by SQLite, and a React + TypeScript frontend. Built as a take-home exercise for a Full Stack Developer role.

## Tech Stack

**Backend:** ASP.NET Core Web API (.NET 10), EF Core + SQLite, FluentValidation, Swagger/OpenAPI
**Frontend:** React 18 + TypeScript, Vite, Axios, plain hooks (no state library)
**Testing:** xUnit, Moq, FluentAssertions, `WebApplicationFactory` integration tests against a real SQLite in-memory database

> **Note on .NET version:** the assignment brief targets .NET Core generically; this was built and tested against the .NET 10 SDK because that's what was available in the dev environment. There's nothing version-specific in the code — retargeting `TargetFramework` in both `.csproj` files to `net8.0` and restoring should work unchanged on an older SDK.

## Quick Start

**Backend** (from `backend/TaskManager.API`):
```bash
dotnet restore
dotnet run
```
API runs at `http://localhost:5050`, Swagger UI at `http://localhost:5050/swagger`. A SQLite file (`tasks.db`) is created automatically and seeded with 5 sample tasks on first run.

**Frontend** (from `frontend`, in a separate terminal):
```bash
npm install
npm run dev
```
Runs at `http://localhost:5173` and proxies `/api` requests to `http://localhost:5050` (see `vite.config.ts`).

**Tests** (from `backend`):
```bash
dotnet test
```
19 tests (unit + integration), all passing.

## Architecture

Standard layered backend: `Controller → Service → Repository → EF Core → SQLite`. DTOs keep the API contract separate from the EF entity; FluentValidation validates request bodies; a small exception-handling middleware turns unhandled errors into a consistent JSON shape with a trace ID.

The frontend is a single page (`TasksPage`) composed of `TaskList` / `TaskCard` / `TaskForm`, with a `useTasks` hook owning all state and API calls via a thin `taskApi` Axios wrapper. No Redux/TanStack Query — the state surface is small enough that plain hooks are clearer than adding a dependency for it.

## API Reference

Base URL: `http://localhost:5050/api`

| Method | Route | Description |
|---|---|---|
| GET | `/tasks?page=1&pageSize=10&status=Todo` | Paginated list, optional status filter |
| GET | `/tasks/{id}` | Single task |
| POST | `/tasks` | Create (`{ title, description? }`) |
| PATCH | `/tasks/{id}` | Partial update (`{ title?, description?, status? }`) |
| DELETE | `/tasks/{id}` | Delete |

Valid `status` values: `Todo`, `InProgress`, `Done`. Invalid status on GET returns `400`; unknown `id` returns `404`.

**Validation:** title required (max 200 chars), description optional (max 2000 chars), `page >= 1`, `1 <= pageSize <= 100`.

## Testing Strategy

- **Unit tests** (`TaskServiceTests`) mock the repository and check business logic in isolation — field mapping, trimming, status parsing, not-found handling.
- **Integration tests** (`TasksControllerTests`) run the full HTTP pipeline via `WebApplicationFactory` against a real SQLite database in `:memory:` mode (an open `SqliteConnection` kept alive for the test), rather than EF Core's InMemory provider. This exercises the actual SQLite provider (constraints, enum-to-string conversion) instead of a different in-memory implementation that can behave differently, and avoids an EF Core "multiple providers registered" error that occurs when swapping providers mid-pipeline with the standard `WebApplicationFactory` override pattern.

## What Was Added for a "Production MVP"

The brief asked to add whatever felt necessary for a production-minded MVP, without over-building a simple prompt. On top of basic CRUD, I added:

- **Status filtering** (`?status=`) on the list endpoint and a dropdown in the UI — the obvious next thing a user reaches for once there's more than a few tasks.
- **Editing a task's title/description** — the API already supported this via `PATCH`, but the original UI only exposed status transitions and delete. Not being able to fix a typo or add detail after creating a task is a basic CRUD gap for a to-do app, so I added an "Edit" action that reuses the existing task form pre-filled.
- **Seed data** on first run, so the app isn't a blank slate when it's opened.
- **Inline delete confirmation** in the UI (replacing a browser `window.confirm`) — small UX gap, cheap to fix.
- **Input validation** on both layers (FluentValidation server-side, required-field check client-side) and a consistent JSON error shape from the API.
- **CORS locked to the frontend origin** rather than left open.

Deliberately **not** added, with reasoning:

- **Authentication** — no multi-user concept in the brief; would default to over-building.
- **Docker** — the app is two `dotnet run` / `npm run dev` commands; a Dockerfile adds ceremony without solving a problem here.
- **EF Core migrations** — using `EnsureCreated()` instead. Migrations matter once a schema needs to evolve safely against production data; a single-table exercise app doesn't need that machinery yet, but it's the first thing I'd add if this were going further (see below).
- **Soft deletes / optimistic concurrency** — no multi-user contention to protect against yet.

## Trade-offs and Known Gaps

- **`EnsureCreated()` instead of migrations.** Fine for a from-scratch SQLite file; wrong for any schema that needs to change without data loss. Real next step: switch to `dotnet ef migrations`.
- **No auth.** Every client sees every task. Fine for a single-user demo, not for anything shared.
- **In-memory pagination sorting.** The repository sorts/pages via EF's query translation (pushed to SQL), so this scales fine for realistic list sizes; it wasn't hand-optimized further since the dataset here is tiny.
- **One residual npm audit finding.** `npm audit` flags `esbuild`/Vite's dev server (via `vite@5`) — a dev-server-only request-forwarding issue (GHSA-67mh-4wv8-2f99), not exploitable in the production build output. Fixing it fully requires Vite 6+, which at time of writing pulls in an experimental bundler engine with peer-dependency conflicts against this project's plugin versions — judged not worth the instability for this exercise. Everything else `npm audit` flagged (including axios SSRF/prototype-pollution CVEs) is patched.
- **No pagination/virtualization on the frontend list rendering** — fine at demo scale, would matter with hundreds of tasks.

## Production Readiness — What I'd Add With More Time

Roughly in priority order if this were going to production:
1. EF Core migrations instead of `EnsureCreated()`
2. Authentication/authorization (even simple API-key or JWT)
3. CI (run `dotnet test` + `npm run build` on push)
4. Structured logging/observability (the app already logs via `ILogger`; would add correlation IDs end-to-end and ship logs somewhere queryable)
5. Optimistic concurrency (a `RowVersion` column) once there's more than one client writing

## Repository

Source: _link added after local verification — see commit history for setup order._
