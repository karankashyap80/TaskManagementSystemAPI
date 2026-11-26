# Task Management System API

RESTful backend API built with *ASP.NET Core, **Entity Framework Core, and **SQL Server*.

## Tech Stack
- C# / ASP.NET Core Web API
- Entity Framework Core
- SQL Server

## Features
- Task endpoints with filtering (status, priority, deadlineBefore)
- DTO mapping (TaskResponseDto, AssignedUserSummaryDto) to exclude sensitive fields like passwordHash
- Layered architecture (Controllers, Services, Repositories, Data, Models)
