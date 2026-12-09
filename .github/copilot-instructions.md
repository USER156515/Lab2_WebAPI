# Інструкції для Copilot (проєкт Lab2_WebAPI)

- Стек: ASP.NET Core Web API, .NET 8, EF Core + PostgreSQL (Npgsql).
- Структура: `Lab2Api` (контролери, DTO, сервіси), `Lab2Api.Core` (моделі),
  `Lab2Api.Infrastructure` (DbContext, міграції), `Lab2Api.Tests` (xUnit + Moq).
- Бізнес-логіка живе в `EntityService`, доступ до даних — через `IEntityRepository`.
  Контролер лише викликає сервіс і мапить винятки на HTTP-коди.
- Для кожної нової функціональності додавай або оновлюй модульні тести в `Lab2Api.Tests`
  (xUnit, репозиторій мокається через Moq).
- Назва гілки: `feature/<JIRA-KEY>-короткий-опис`. Повідомлення комітів починай з ключа Jira.
- У заголовку й описі Pull Request обов'язково вказуй ключ і посилання на User Story в Jira.
- Перед завершенням запускай `dotnet build Lab2.sln` і `dotnet test Lab2.sln`.