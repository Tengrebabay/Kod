# 📖 Kurulum Kılavuzu

## Gereksinimler
- .NET 8 SDK
- Visual Studio 2022
- MAUI Workload

## Backend Kurulumu

```bash
cd BookTracker.API
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

## Frontend Kurulumu

```bash
cd BookTracker.Mobile
dotnet workload restore
dotnet build -t:Run -f net8.0-android
```