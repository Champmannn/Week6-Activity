# HelpdeskPatchDemo

A small console harness for the Week 6 Helpdesk CSV parsing exercise. It demonstrates quoting each field and parsing quoted commas and doubled quote marks. The sample targets .NET 10; adapt the implementation to the target framework used by your own capstone.

Run with `dotnet run`. Run tests with `dotnet test .\HelpdeskPatchDemo.Tests\HelpdeskPatchDemo.Tests.csproj` when NuGet restore is available.

This sample fixes the ticket CSV defect only. The user file and hard-coded paths in the exercise are not reused; demo data goes under the current user's AppData. `SecuritySamples.cs` contains PBKDF2, CSV report, and logging helpers for study. It does not implement the capstone's database login or UI. Wire authentication to your actual users table using parameterized SQL and one generic failure message. Never log a password or commit credentials.
