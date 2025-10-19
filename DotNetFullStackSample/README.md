# DotNetFullStackSample

Simple end-to-end sample built with .NET:

- `Server`: ASP.NET Core Web API that exposes a Todo endpoint.
- `Client`: ASP.NET Core MVC app that calls the API and renders HTML.

## Prerequisites

- .NET SDK 9.0 or later

## Getting started

1. Start the API in a first terminal:

   ```bash
   cd Server
   dotnet restore
   dotnet run
   ```

   The API listens on `http://localhost:5000` and Swagger UI is available at `http://localhost:5000/swagger`.

2. Start the client in another terminal:

   ```bash
   cd Client
   dotnet restore
   dotnet run
   ```

   The MVC app serves `http://localhost:5010` and calls the API to load the todo list.

## API quick reference

- `GET http://localhost:5000/api/todos`: list all todo items
- `POST http://localhost:5000/api/todos` with body `{"title":"Buy milk"}`: add an item
- `POST http://localhost:5000/api/todos/{id}/toggle`: toggle completion state

## Folder layout

```
DotNetFullStackSample/
├── Client/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   ├── wwwroot/
│   └── Client.csproj
├── Server/
│   ├── Controllers/
│   ├── Models/
│   ├── Properties/
│   ├── Repositories/
│   ├── Server.csproj
│   └── Program.cs
└── DotNetFullStackSample.sln
```

## Ideas to extend

- Persist todos with a database (for example Entity Framework Core).
- Add authentication and authorization.
- Containerize both apps with Docker for easier local setup.
