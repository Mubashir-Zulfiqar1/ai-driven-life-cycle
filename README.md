# ai-driven-life-cycle

Hands-on workshop — Build an AI-Driven SDLC with GitHub and GitHub Copilot Free.

## Lab 2 — Task Management Web API

A minimal ASP.NET Core Web API for managing tasks, with in-memory storage.

### Endpoints

- `GET /tasks` — list all tasks
- `GET /tasks/{id}` — get one task (404 if missing)
- `POST /tasks` — create a task with `{ "title": "..." }` (400 if the title is empty)
- `POST /tasks/{id}/complete` — mark a task complete (404 if missing)

### Run

```bash
dotnet run --project TaskApi
```

Swagger UI is available at `/swagger` in Development.

### Build and test

```bash
dotnet build
dotnet test
```
