# Migrations workflow for JwtExample

This file documents how to work with Entity Framework Core migrations in this project.

Notes:

- The project uses Microsoft.EntityFrameworkCore.SqlServer (EF Core 8) and migrations for schema management.
- At startup the application calls `db.Database.Migrate()` to apply any pending migrations automatically.

Common commands (run in `d:\source\JwtExample\JwtExample`):

- Create a new migration (developer machine):

```powershell
# Create a migration named AddWhatever
dotnet ef migrations add AddWhatever --project . --startup-project .
```

- Apply migrations to the database:

```powershell
dotnet ef database update --project . --startup-project .
```

- Remove the last migration (if not yet applied):

```powershell
dotnet ef migrations remove --project . --startup-project .
```

Baseline an existing database (if the DB already contains the tables):

- If your database already has the current schema (e.g. because it was created earlier with EnsureCreated), you should create a baseline migration that does not perform DDL. One safe approach:
  1. `dotnet ef migrations add InitialCreate` (will scaffold create table statements)
  2. Edit the generated migration file under `Migrations/` and make the `Up` and `Down` methods empty (no-op).
  3. `dotnet ef database update` — this will insert the migration record into `__EFMigrationsHistory` without re-creating tables.

Notes and cautions:

- Prefer using migrations from project start to track schema changes. Avoid `EnsureCreated()` in production scenarios.
- In team environments prefer using migrations checked into source control; one person generates the migration and others apply it with `dotnet ef database update`.
- Consider adding `dotnet-ef` as a local tool manifest for reproducibility, or ensure team members have the global tool installed (`dotnet tool install -g dotnet-ef`).

If you want, I can:

- Convert the baseline migration to be more explicit, or drop existing tables and let EF create them (dangerous if there is data).
- Add a `tools manifest` to the repo so `dotnet tool restore` installs `dotnet-ef` locally.
- Add a sample script that runs migrations during CI/CD.
