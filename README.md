# Student API

ASP.NET Core Web API built with **.NET 10**, **Entity Framework Core (Code First)** and **NSwag**.

## Tables / Controllers

| Controller | Table | Columns |
|---|---|---|
| `StudentsController` | `Students` | Id (PK), FullName, CollegeProgram, YearInProgram, FavoriteMajorCourse, FavoriteElectiveCourse |
| `HobbiesController` | `Hobbies` | Id (PK), Name, Category, YearsPracticing, HoursPerWeek, Description |

Each controller supports full CRUD:

| Operation | Route |
|---|---|
| Read (first five) | `GET api/{controller}` or `GET api/{controller}/0` |
| Read (single) | `GET api/{controller}/{id}` |
| Create | `POST api/{controller}` |
| Update | `PUT api/{controller}/{id}` |
| Delete | `DELETE api/{controller}/{id}` |

The Read action takes a nullable `int? id`. If the id is null or 0, it returns the first five rows of the table.

## Project structure

```
StudentApi/
├── Controllers/   StudentsController.cs, HobbiesController.cs
├── Models/        Student.cs, Hobby.cs
├── Data/          AppDbContext.cs (DbSets + HasData seed data)
├── Migrations/    InitialCreate migration + model snapshot
└── Program.cs     EF Core, NSwag and migration startup
```

## Running

1. Open `StudentApi.csproj` in Visual Studio 2026 (or run `dotnet run`).
2. On startup the app applies the migrations in the `Migrations` folder, which creates `studentapi.db` (SQLite) and seeds both tables.
3. Swagger UI (NSwag) opens at `/swagger`.

## Packages

- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.EntityFrameworkCore.Design
- NSwag.AspNetCore
