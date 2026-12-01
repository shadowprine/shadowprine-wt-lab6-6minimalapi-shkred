# WT-6 — Music Library Minimal API

Лабораторная работа № 6 по дисциплине «Web-технологии».
REST API для предметной области «Музыкальный сервис / медиатека», вариант № 13.

## Технологии и ограничения
- C# и .NET 8;
- ASP.NET Core Minimal API;
- JSON для передачи данных;
- единое временное хранилище `TrackStore` в памяти;
- OpenAPI через `Swashbuckle.AspNetCore`, совместимый с .NET 8;
- Docker и Render Web Service.

PostgreSQL, Entity Framework Core, ORM и другие СУБД в WT-6 не используются. Данные сбрасываются после перезапуска процесса.

## Основные endpoints
| Метод | URL | Назначение |
|---|---|---|
| GET | `/` | Проверить работу приложения |
| GET | `/api/info` | Получить информацию об API |
| GET | `/openapi/v1.json` | Получить OpenAPI-документ |
| GET | `/api/tracks` | Получить все треки |
| GET | `/api/tracks/{id}` | Получить трек по идентификатору |
| GET | `/api/tracks?search=...` | Поиск по названию, исполнителю, альбому, жанру или типу записи |
| POST | `/api/tracks` | Создать трек, Id назначается сервером |
| PUT | `/api/tracks/{id}` | Изменить существующий трек |
| DELETE | `/api/tracks/{id}` | Удалить трек |

## HTTP-статусы
| Ситуация | Статус |
|---|---|
| Успешный GET или PUT | `200 OK` |
| Успешный POST | `201 Created` |
| Успешный DELETE | `204 No Content` |
| Некорректные данные | `400 Bad Request` |
| Объект не найден | `404 Not Found` |

## Пример JSON для POST/PUT
```json
{
  "title": "Midnight Walk",
  "artistName": "Neon Horizon",
  "albumTitle": "Midnight Walk",
  "genre": "Electronic",
  "durationSeconds": 198,
  "releaseYear": 2026,
  "trackType": "Студийная запись",
  "coverImage": "/images/covers/default.svg",
  "isAvailable": true
}
```

Клиент не передаёт `id`: сервер назначает следующий идентификатор и при POST возвращает `201 Created` с заголовком `Location`.

## Локальный запуск
```powershell
dotnet restore
dotnet build
dotnet run --no-launch-profile
```
Приложение слушает `http://0.0.0.0:10000`. Проверка: `http://localhost:10000/`.

## Проверка запросов
Открой `wt-lab6-6minimalapi-shkred.http` в Visual Studio 2022 (если HTTP-файлы поддерживаются установленной версией) либо используй `curl.exe`, Postman или скрипт:
```powershell
powershell -ExecutionPolicy Bypass -File ..\Automation\Verify-Api.ps1
```
Сценарий выполняет 12 проверок, включая полный цикл POST → PUT → DELETE,
статусы 200/201/204/400/404 и документ `/openapi/v1.json`.

## Docker
```powershell
docker build -t wt-lab6-6minimalapi-shkred .
docker run --rm -p 10000:10000 wt-lab6-6minimalapi-shkred
```

GitHub: `https://github.com/shadowprine/shadowprine-wt-lab6-6minimalapi-shkred`
Render: `https://wt-lab6-6minimalapi-shkred.onrender.com`

Публичный сервис проверен: корневой маршрут, CRUD-операции и OpenAPI доступны после Docker-развёртывания.
