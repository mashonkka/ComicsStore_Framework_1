# ComicsStore API

REST API для управления коллекцией комиксов, реализованный на ASP.NET Core (.NET 10).

## Технологии

- **Платформа:** .NET 10, ASP.NET Core Web API
- **Документация:** Swagger / Swashbuckle
- **Хранилище:** In-memory (`ConcurrentDictionary`, без БД)
- **Архитектура:** Controller → Service → Repository

## Структура проекта

```
ComicsStore/
├── Controllers/
│   └── ComicsController.cs       # HTTP-эндпоинты
├── Exceptions/
│   ├── NotFoundException.cs      # 404
│   └── ValidationException.cs   # 400
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs    # Глобальная обработка ошибок
│   ├── RequestLoggingMiddleware.cs  # Логирование запросов/ответов
│   └── RequestTimingMiddleware.cs   # Измерение времени выполнения
├── Models/
│   ├── Comic.cs                  # Доменная модель
│   ├── ComicDto.cs               # DTO для ответов
│   ├── CreateComicRequest.cs     # Модель запроса с валидацией
│   └── ErrorResponse.cs         # Унифицированный формат ошибок
├── Services/
│   ├── IComicRepository.cs
│   ├── ComicRepository.cs        # In-memory хранилище
│   ├── IComicService.cs
│   └── ComicService.cs          # Бизнес-логика
└── Program.cs
```

## Запуск

```bash
cd ComicsStore
dotnet run
```

После запуска:
- API: `http://localhost:5012`
- Swagger UI: `http://localhost:5012/swagger`

## Эндпоинты

| Метод | Путь | Описание |
|-------|------|----------|
| `GET` | `/api/comics` | Получить список всех комиксов |
| `GET` | `/api/comics/{id}` | Получить комикс по ID |
| `POST` | `/api/comics` | Добавить новый комикс |

## Модель комикса

### Запрос (POST /api/comics)

```json
{
  "title": "Хранители",
  "author": "Алан Мур",
  "artist": "Дэйв Гиббонс",
  "publisher": "DC Comics",
  "year": 1987,
  "price": 4000
}
```

| Поле | Тип | Правила валидации |
|------|-----|-------------------|
| `title` | string | Обязательное, 1–200 символов |
| `author` | string | Обязательное, 2–150 символов |
| `artist` | string | Обязательное, 2–150 символов |
| `publisher` | string | Обязательное, 2–150 символов |
| `year` | int | 1800–2100 |
| `price` | decimal | 0–100 000 |

### Ответ

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "title": "Хранители",
  "author": "Алан Мур",
  "artist": "Дэйв Гиббонс",
  "publisher": "DC Comics",
  "year": 1987,
  "price": 4000
}
```

## Формат ошибок

Все ошибки возвращаются в едином формате:

```json
{
  "code": "VALIDATION_ERROR",
  "message": "Цена не может быть отрицательной",
  "requestId": "b1e2c3d4-...",
  "details": null
}
```

| Код | HTTP-статус | Описание |
|-----|-------------|----------|
| `VALIDATION_ERROR` | 400 | Ошибка валидации входных данных |
| `NOT_FOUND` | 404 | Комикс не найден |
| `CONFLICT` | 409 | Конфликт данных |
| `INTERNAL_ERROR` | 500 | Внутренняя ошибка сервера |

## Middleware

### RequestLoggingMiddleware
Логирует каждый входящий запрос и исходящий ответ. Добавляет заголовок `X-Request-Id` в ответ для трассировки.

### ErrorHandlingMiddleware
Перехватывает все необработанные исключения и преобразует их в JSON-ответ с соответствующим HTTP-статусом.

### RequestTimingMiddleware
Измеряет время обработки каждого запроса и добавляет заголовок `X-Execution-Time` (например, `X-Execution-Time: 12ms`).

## Используемые паттерны

### Repository Pattern
Слой `IComicRepository` / `ComicRepository` изолирует логику доступа к данным от бизнес-логики. Благодаря этому при переходе с in-memory хранилища на БД достаточно заменить только реализацию репозитория, не затрагивая сервис и контроллер.

### Service Layer (Facade)
`ComicService` инкапсулирует всю бизнес-логику: валидацию данных, маппинг между `Comic` и `ComicDto`, вызовы репозитория. Контроллер остаётся тонким — только приём HTTP-запроса и формирование ответа.

### DTO (Data Transfer Object)
`ComicDto` отделяет внутреннюю доменную модель `Comic` от того, что возвращается клиенту. Это позволяет изменять структуру БД, не изменяя API, и наоборот.

### Dependency Injection
Все зависимости (`IComicRepository`, `IComicService`) регистрируются в DI-контейнере ASP.NET Core и внедряются через конструктор. Это упрощает тестирование (можно подменить реализацию моком) и снижает связность компонентов.

### Middleware Pipeline (Chain of Responsibility)
Три middleware выстроены в цепочку: `RequestLoggingMiddleware` → `ErrorHandlingMiddleware` → `RequestTimingMiddleware` → контроллер. Каждое звено отвечает за одну задачу и вызывает следующее через `_next(context)`.

### Options Pattern
`ApiBehaviorOptions` настраивается через `builder.Services.Configure<>()`, что позволяет централизованно управлять поведением MVC без изменения кода контроллеров.

---

## HTTP-тесты

Готовые запросы находятся в файле `ComicsStore.http`. Открыть и выполнить можно прямо из VS Code (расширение REST Client) или через встроенный HTTP-клиент Visual Studio.

Файл содержит 11 запросов: успешные сценарии и проверки валидации.
