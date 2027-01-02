# Campus App

Campus App is a web application for students. It brings timetables, deadlines, the restaurant menu, events, news, notifications, student clubs, deals and jobs together in one place.

The goal of this project is to connect Campus App securely to an external MCP server, so that AI clients such as Claude and ChatGPT can retrieve campus information.

**Tech stack:** .NET 9, ASP.NET Core, Blazor WebAssembly, FastEndpoints, Entity Framework Core, MySQL, ASP.NET Core Identity and OpenIddict.

## Getting started

You need the .NET 9 SDK and MySQL 8 (or Docker).

1. Clone the repository.
2. Create the file `src/Rise.Server/.env`:

   ```
   DB_CONNECTION="Server=localhost;Port=3306;Database=CampusAppDb;User=<user>;Password=<password>;"
   ```

   To use the database from the `docker` folder, run `docker compose up -d` in that folder and use `Port=13306;User=root;Password=root`.

3. Start the application from the root folder:

   ```
   dotnet run --project src/Rise.Server
   ```

4. Open https://localhost:5001.

In Development, migrations are applied automatically on startup and the database is filled with test data. Existing data is kept.

The `.env` file must not be committed to Git.

### Test accounts (local development only)

Password: `A1b2C3!`

- Student: `jane.doe@student.hogent.be`
- Administrator: `admin@example.com`

## Connecting to the MCP server

The MCP server is a separate project ([MCP-CampusApp](https://github.com/ErayKoksoy/MCP-CampusApp)).

```
AI client  ->  MCP-CampusApp  ->  Campus App API  ->  database
```

The MCP server never accesses the database directly. Everything goes through the Campus App API, which checks who the user is and what they are allowed to do.

To support this, Campus App uses OAuth 2.0 / OpenID Connect with OpenIddict. The existing cookie login keeps working.

| Part | Status |
|---|---|
| OpenIddict tables in the database | Done |
| Issuing tokens (authorization and token endpoints) | Done |
| Securing the API with tokens, scopes and roles | Done |
| Connecting the MCP server | Done |

The token login is only switched on in Development.

Tokens are only accepted on these read routes, each with its own right. The list lives in `OAuthSettings.cs`.

| Route | Scope |
|---|---|
| `/api/lessons` and `/api/lessons/next` | `lessons.read` |
| `/api/deadlines` | `deadlines.read` |
| `/api/notifications/mine` | `notifications.read` |
| `/api/absences/{Day}` | `absences.read` |

Security principles:

- Through AI, users only see what they are allowed to see in Campus App itself.
- The AI client never receives the user's password.
- Secrets are not stored in the source code.

## Development

```
dotnet build
dotnet test
```

New migration:

```
dotnet ef migrations add <Name> --project src/Rise.Persistence --startup-project src/Rise.Server
```

## Project structure

The project folders and namespaces are still named `Rise` in the code.

| Project | Contents |
|---|---|
| `Rise.Domain` | Domain model and business rules |
| `Rise.Services` | Application logic |
| `Rise.Persistence` | Database, migrations and test data |
| `Rise.Server` | API and authentication |
| `Rise.Client` | Blazor frontend |
| `Rise.Shared` | Shared contracts and DTOs |

## How the AI gets your lesson

```mermaid
flowchart LR
    A[You ask] --> B[Campus App<br>log in and Allow]
    B -->|token 1 + refresh token| C[AI app<br>Inspector for now]
    C -->|token 1| D[MCP server<br>checks token 1]
    D -->|token 1| E[Campus App<br>swaps it for token 2]
    E -->|MCP server uses token 2| F[Campus App API<br>only your lesson]
```

| Key | What it is for | Valid |
|---|---|---|
| Token 1 | Only to get into the MCP server | 5 minutes |
| Refresh token | Gets a new token 1 without logging in again | 14 days |
| Token 2 | Only for the Campus App API, to get your lesson | short |
