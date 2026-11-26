# Wellness Center Management System

ASP.NET Core Blazor Web App (.NET 8) where members reserve group fitness classes and an admin manages members and the class schedule.

## How to run

1. Install the .NET 8 SDK (or Visual Studio 2022 with the ASP.NET workload).
2. In the project folder run `dotnet run` (or open WellnessCenter.csproj in Visual Studio and press F5).
3. Open the address shown in the terminal.

The app creates `wellness.db` (SQLite) with sample data on first run. Delete it to reset the data.

## Demo accounts

Password for all: `Password1!`

- admin (Admin)
- emma (Member)
- noah (Member)

## Features

- Log in / log out with two roles (Admin, Member) and member sign up
- Admin: add, edit, delete, and search members
- Admin: add, edit, and delete classes with a capacity limit
- Members: view the schedule, reserve a class, cancel a reservation

## Tech stack

C#, ASP.NET Core 8 Blazor (Interactive Server), Entity Framework Core 8, SQLite, Bootstrap 5.
