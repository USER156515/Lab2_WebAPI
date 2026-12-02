# ASP.NET Core Web API — Лабораторна робота 3

## Опис
REST API на ASP.NET Core (.NET 8) з Entity Framework Core і PostgreSQL.
Застосунок запускається як багатоконтейнерний через Docker Compose.

## Архітектура
Застосунок складається з трьох контейнерів:

| Контейнер | Призначення | Доступ |
|---|---|---|
| lab3-api | ASP.NET Core Web API | http://localhost:8080 |
| lab3-db | PostgreSQL 16 | лише всередині мережі Docker (порт 5432) |
| lab3-pgadmin | Адміністрування БД (pgAdmin 4) | http://localhost:5050 |

- Контейнери з'єднані спільною мережею `lab3-network`. API підключається до БД за ім'ям сервісу `db`.
- Дані PostgreSQL зберігаються в Docker Volume `postgres_data`, дані pgAdmin у `pgadmin_data`.
- Параметри підключення та паролі передаються через змінні середовища з файлу `.env`.
- Міграції EF Core застосовуються автоматично під час старту API.

## Структура проєкту
- `Lab2Api` — Web API (контролери, DTO, сервіси)
- `Lab2Api.Core` — модель `Entity`
- `Lab2Api.Infrastructure` — `AppDbContext` і міграції
- `Lab2Api.Tests` — модульні тести (xUnit, Moq)

## Вимоги
- Docker Desktop
- Git
- .NET 8 SDK (лише для локальної збірки й тестів)

## Налаштування
Створіть файл `.env` на основі `.env.example`:

```powershell
Copy-Item .env.example .env
```

Вкажіть власні значення:

| Змінна | Призначення |
|---|---|
| POSTGRES_DB | назва бази даних |
| POSTGRES_USER | користувач PostgreSQL |
| POSTGRES_PASSWORD | пароль PostgreSQL |
| PGADMIN_DEFAULT_EMAIL | email для входу в pgAdmin |
| PGADMIN_DEFAULT_PASSWORD | пароль для входу в pgAdmin |

Файл `.env` містить паролі й не додається до репозиторію.

## Запуск
```powershell
docker compose up -d --build
docker compose ps
```
Контейнер `lab3-db` має мати статус `healthy`, інші `running`.

## Доступ до сервісів
- Swagger: http://localhost:8080/swagger
- pgAdmin: http://localhost:5050 (дані для входу з `.env`)

## Підключення до PostgreSQL у pgAdmin
*Servers → Register → Server*:
- Name: `lab3-db`
- Host name/address: `db`
- Port: `5432`
- Maintenance database: значення `POSTGRES_DB`
- Username: значення `POSTGRES_USER`
- Password: значення `POSTGRES_PASSWORD`

## API
| Метод | Маршрут | Призначення |
|---|---|---|
| POST | /api/v1/entities | створення запису |
| GET | /api/v1/entities | список із пагінацією (`page`, `pageSize`) і пошуком (`search`) |
| PUT | /api/v1/entities/{id} | оновлення запису |
| DELETE | /api/v1/entities/{id} | видалення запису |

## Перевірка збереження даних
1. Створити запис через Swagger (`POST /api/v1/entities`).
2. Зупинити контейнери: `docker compose down`.
3. Запустити знову: `docker compose up -d`.
4. Виконати `GET /api/v1/entities`: запис на місці, бо дані зберігаються у volume.

## Тести
```powershell
dotnet test Lab2.sln
```

## Зупинка
```powershell
docker compose down
```
Команда `docker compose down -v` також видаляє томи разом з усіма даними.