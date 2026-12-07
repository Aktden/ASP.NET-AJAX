# Логирование запросов и обработка ошибок

**Билет № 3 · ASP.NET Core · .NET 8**

Web API записывает каждый запрос в консоль и `logs/requests.log`. При исключении клиент получает JSON с `traceId`, по которому можно найти нужную строку в журнале.

![Результаты запуска API. Слева ответ 200, справа ответ 500, снизу журнал с совпадающим идентификатором ошибки](docs/api-demo.png)

На снимке показаны два реальных запроса к локальному API и соответствующие строки из файла. `TraceId` запроса с ошибкой выделен в обоих местах.

## Быстрый запуск

Установите **.NET 8 SDK** и выполните команды из папки `exam-tickets`.

```bash
cd aspnet-ticket-3
dotnet run --urls http://localhost:5080
```

Оставьте сервер запущенным. Во втором окне PowerShell выполните команды из папки `aspnet-ticket-3`.

```powershell
curl.exe -i http://localhost:5080/api/ok
curl.exe -i http://localhost:5080/api/boom
Get-Content .\logs\requests.log -Tail 2
```

В Linux и macOS те же запросы выполняются командой `curl -i`, а журнал можно посмотреть через `tail -n 2 logs/requests.log`.

## Что проверить

| Запрос | Статус | Тело ответа |
| --- | --- | --- |
| `GET /api/ok` | `200 OK` | `{"message":"OK"}` |
| `GET /api/boom` | `500 Internal Server Error` | JSON с полями `error` и `traceId` |

При каждом запросе `traceId` генерируется заново. В примере ниже он совпадает с выделенным значением на снимке.

```json
{
  "error": "Внутренняя ошибка сервера.",
  "traceId": "0ed5a472479045fabc9ad89065a4bb13"
}
```

Скопируйте `traceId` из JSON и найдите его в `logs/requests.log`. В строке будут метод `GET`, путь `/api/boom`, статус `500` и длительность в миллисекундах. Повторный запрос запишет новый идентификатор.

## Как проходит запрос

```mermaid
flowchart TD
    A["HTTP-запрос"] --> B["Логирование запускает таймер и создаёт TraceId"]
    B --> C["Глобальный обработчик вызывает эндпоинт"]
    C -->|Успех| D["Ответ 200"]
    C -->|Исключение| E["Ответ 500 с error и traceId"]
    D --> F["Логирование читает итоговый статус"]
    E --> F
    F --> G["Консоль и requests.log"]
```

**Для защиты.** В [`Program.cs`](Program.cs) логирование зарегистрировано первым, поэтому оно оборачивает обработчик исключений. Когда обработчик формирует ответ с кодом `500`, блок `finally` логирующего middleware считывает уже установленный статус. `ILogger` передаёт запись встроенному консольному и файловому провайдерам.

| Файл | Роль |
| --- | --- |
| [`RequestLoggingMiddleware.cs`](Middleware/RequestLoggingMiddleware.cs) | Создаёт идентификатор запроса, замеряет время через `Stopwatch` и пишет итоговые поля в лог. |
| [`GlobalExceptionMiddleware.cs`](Middleware/GlobalExceptionMiddleware.cs) | Перехватывает необработанное исключение и возвращает JSON со статусом `500`, если ответ ещё не начал отправляться. |
| [`RequestFileLoggerProvider.cs`](Logging/RequestFileLoggerProvider.cs) | Добавляет записи о запросах в файл и синхронизирует запись при параллельных запросах. |

[Условие билета](https://github.com/yaroslavrychikin-crypto/bileti/blob/main/asp.net.md) · [К списку проектов](../README.md)
