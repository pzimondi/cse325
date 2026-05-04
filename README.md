# CSE325 - .NET Software Development

Coursework and assignments for **CSE325.002 - .NET Software Development** at BYU-Idaho.

This repo holds my work for the course, organized by week. Each week's folder
contains its own projects, notes, and any supporting files for that week's
assignment.

## Structure

```
cse325/
├── global.json          # Pins the .NET 8 SDK for all projects
├── .gitignore
├── README.md
└── w01/                 # Week 1 - Build .NET Applications with C#
    ├── notes.md
    ├── HelloWorld/
    ├── DotNetDependencies/
    ├── DotNetDebugging/
    ├── DotNetFiles/
    └── ContosoPizza/
```

## Weeks

| Week | Topic | Folder |
|------|-------|--------|
| W01  | Build .NET Applications with C# | [w01/](./w01) |

## Environment

- **.NET SDK:** 8.0 LTS (pinned via `global.json`)
- **Editor:** Visual Studio Code with the C# extension
- **OS:** Windows

## Running a project

From the repo root:

```bash
cd w01/<ProjectName>
dotnet run
```

For the ContosoPizza web API specifically, after `dotnet run` you can hit it at:

- `http://localhost:5115/pizza` — the Pizza endpoints
- `http://localhost:5115/swagger` — Swagger UI for testing CRUD operations
