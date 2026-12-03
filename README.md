# ClaimTrack SK

A full-stack auto insurance claims tracker. Drivers file collision claims, and adjusters review them and move them through a set of allowed statuses. Every status change is recorded with who made it and when.

Built with **C# / ASP.NET Core**, **React + TypeScript**, **SQL Server**, automated tests at two levels, and an **Azure Pipelines** CI pipeline that builds and tests every pull request.

![ClaimTrack SK demo](docs/screenshots/demo.gif)

---

## Features

- **File a claim**: plate number, collision date, location and description. All fields are required, and plates are stored in capitals.
- **Review claims**: adjusters see every claim, newest first, and can filter by status.
- **Status workflow with rules**: a claim can only move forward:

  ```
  Submitted  →  UnderReview  →  Approved
                            →  Denied
  ```

  Anything else (for example, jumping from Submitted straight to Approved, or going backwards) is rejected by the API with `400 Bad Request`.
- **Audit history**: each status change is saved with the adjuster's name and a timestamp.

## Tech stack

| Area | Tools |
| --- | --- |
| Back end | C#, .NET 10, ASP.NET Core minimal APIs, Entity Framework Core 10 |
| Database | SQL Server 2022 (running in Docker for local development) |
| Front end | React 19, TypeScript, Vite |
| Testing | xUnit (back end), Vitest + React Testing Library (front end) |
| CI | Azure Pipelines (YAML), runs on every pull request to `main` |
| Planning | Azure Boards: user stories with acceptance criteria, two sprints |
| Source control | Git and GitHub, one branch and pull request per feature |

## How it fits together

```
Browser (React + TypeScript, localhost:5173)
        │  fetch() calls with JSON
        ▼
Claims API (ASP.NET Core, localhost:5129)
        │  Entity Framework Core
        ▼
SQL Server (Docker container, localhost:1433)
```

## API endpoints

| Method | Endpoint | What it does |
| --- | --- | --- |
| `GET` | `/claims?status=UnderReview` | List claims, newest first. `status` is optional. |
| `GET` | `/claims/{id}` | One claim with its full status history |
| `POST` | `/claims` | File a new claim |
| `POST` | `/claims/{id}/status` | Change a claim's status (only allowed moves) |

## Project structure

```
claimtrack-sk/
├── src/ClaimTrack.Claims/         C# API: Claim model, DbContext, endpoints, migrations
├── tests/ClaimTrack.Claims.Tests/ xUnit tests for the status rules
├── claimtrack-web/                React + TypeScript front end and Vitest tests
├── azure-pipelines.yml            CI pipeline
└── ClaimTrack.slnx                .NET solution
```

## Run it locally

**You need:** .NET 10 SDK, Node.js (LTS), Docker Desktop, and the EF Core tool:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

**1. Start SQL Server in Docker**

```powershell
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=ClaimTrack_Dev123!" -p 1433:1433 --name claimtrack-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

(This password is for local development only.)

**2. Create the database and start the API**

```powershell
cd src/ClaimTrack.Claims
dotnet ef database update
dotnet run
```

The API runs at `http://localhost:5129`.

**3. Start the front end** (in a second terminal)

```powershell
cd claimtrack-web
npm install
npm run dev
```

Open `http://localhost:5173`.

## Tests

```powershell
dotnet test          # from the repo root: 7 xUnit tests for the status rules
cd claimtrack-web
npm test             # Vitest + React Testing Library: form validation test
```

The pipeline runs both on every pull request. Here it is catching a test I broke on purpose, and passing again once it was fixed:

| Broken on purpose | Fixed |
| --- | --- |
| ![Failed pipeline run](docs/screenshots/pipeline-red.png) | ![Passing pipeline run](docs/screenshots/pipeline-green.png) |

## How the work was planned

The work was tracked as six user stories with acceptance criteria in Azure Boards, split across two sprints, with one branch and pull request per story.

![Azure Boards sprint](docs/screenshots/boards.png)

## Design decisions

- **The status rule lives inside the `Claim` class**, not in the endpoint. That keeps the business rule in one place and makes it easy to unit test without a database or a web server.
- **Statuses are stored as text** (`"Approved"`) instead of numbers, so the database is readable and the JSON the API returns is clear to the front end.
- **The front end mirrors the rule** with a `nextSteps` map, so adjusters only see buttons for moves the API will accept. The API still enforces the rule, because the front end can't be trusted on its own.
- **Code-first database with EF Core migrations**, so the schema is versioned in Git alongside the code.
- **Versions are pinned** (EF Core 10.0.15) after .NET 11 came out during the build and the newest EF Core package stopped working with .NET 10.
- **Secrets stay out of the repo.** The only password in this repo is the throwaway local Docker one.

## Deployment

The app currently runs locally. I started an Azure deployment: the resource group and Azure SQL logical server were created, but my Azure for Students subscription blocks the free-tier database in its allowed regions. The plan is App Service (API), Azure SQL Basic tier (database) and Static Web Apps (front end), with a deploy stage added to the existing pipeline that runs only after all tests pass on `main`.

## What's next

- [ ] Show each claim's status history on the page
- [ ] Integration test with Testcontainers (real API against a throwaway SQL Server)
- [ ] Playwright end-to-end test: file a claim and see it in the list
- [ ] Deploy to Azure with a deploy stage in the pipeline
- [ ] Documents service for damage photos (Azure Blob Storage) and notes (Cosmos DB)
- [ ] Sign-in so only adjusters can change statuses

## What I learned
        This type of project was one of a kind for me and for the first time as well where I alone had done everthing from devlopment to the pipelines. I had intitally decided to deploy the website on cloud with azure. but with my student plan I couldn't make a complete database but managed to create a server with my plan. I haven't decided if I want to deploy it to the server. Maybe,who knows.

---

Built by **Krish Shastri** · [LinkedIn](https://linkedin.com/in/krish-shastri) · krishshastri05@gmail.com
