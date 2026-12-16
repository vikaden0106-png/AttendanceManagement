# AttendanceManagement — учёт посещаемости

Учебный проект на C# и .NET 8: серверное API, веб-интерфейс Blazor, доступ к SQL Server через Entity Framework Core и тесты репозитория.

## Состав проекта

- `AttendanceManagement.API` — HTTP API и Swagger.
- `AttendanceManagement.Domain` — сущности и интерфейсы репозиториев.
- `AttendanceManagement.Infrastructure` — работа с базой данных, миграции и демонстрационные данные.
- `AttendanceManagement.Front` — веб-интерфейс Blazor.
- `AttendanceManagement.Tests` — автоматические тесты.
- `AttendanceManagement.sln` — решение для Visual Studio.

## Требования

- Windows с .NET 8 SDK или Visual Studio 2022 с поддержкой ASP.NET.
- SQL Server Express LocalDB (экземпляр `MSSQLLocalDB`). Для другого SQL Server измените `ConnectionStrings:Database` в `AttendanceManagement.API/appsettings.json`.

## Запуск

Скачайте репозиторий через **Code → Download ZIP**, распакуйте архив и откройте `AttendanceManagement.sln` или терминал в корневой папке решения.

Восстановите зависимости:

```powershell
dotnet restore AttendanceManagement.sln
```

В первом терминале запустите API с созданием базы по миграциям и заполнением демонстрационными данными:

```powershell
dotnet run --project AttendanceManagement.API --launch-profile https -- --SeedDemoData=true
```

Параметр `SeedDemoData` включайте только для учебной демонстрационной базы. В исходных настройках он выключен. Для работы без демонстрационных данных сначала примените миграции через EF Core, затем запускайте API без этого параметра.

Во втором терминале запустите интерфейс:

```powershell
dotnet run --project AttendanceManagement.Front --launch-profile http
```

Интерфейс: http://localhost:5174

Swagger API: https://localhost:7253/swagger

Если локальный сертификат ASP.NET ещё не настроен, выполните `dotnet dev-certs https --trust` и подтвердите установку сертификата средствами операционной системы.

## Тесты

```powershell
dotnet test AttendanceManagement.sln
```

## Просмотр на GitHub

GitHub позволяет просмотреть исходники и скачать весь проект. Для работы приложения нужно запустить сервер, интерфейс и базу данных по инструкции выше; сам репозиторий не размещает работающий сайт.
