# Parts Unlimited — непрерывная интеграция на GitHub Actions

Лабораторные работы по дисциплине «Программная инженерия» (РТУ МИРЭА):

* **Тема 4.0.** Настройка обработчика (агента) для сборочной линии.
* **Тема 4.1.** Включение непрерывной интеграции.

В методичке работы выполняются в Azure DevOps. Здесь они сделаны на GitHub,
у которого для всех понятий есть прямые аналоги:

| Azure DevOps | GitHub |
|---|---|
| Командный проект Parts Unlimited | Этот репозиторий (учебный сайт Parts Unlimited на ASP.NET Core) |
| Azure Pipelines (конвейер сборки) | GitHub Actions (workflow в `.github/workflows`) |
| Агент, размещённый в Microsoft | Раннер, размещённый в GitHub (`ubuntu-latest`) |
| Локальный (self-hosted) агент, пул Default | Self-hosted runner репозитория |
| Возможности (Capabilities) / Потребности (Demands) | Метки раннера / `runs-on` |
| Личный маркер доступа (PAT) для регистрации агента | Регистрационный токен раннера |
| Вкладка «Переменные» | Блок `env:` |
| Вкладка «Триггеры» → «Включить непрерывную интеграцию» | `on: push` |
| Вкладка «Хранение» (Retention) | `retention-days` у артефактов |
| Вкладка «Тесты» | Сводка тестов (GitHubActionsTestLogger) и артефакт `.trx` |

## Структура

```
PartsUnlimited.sln
src/PartsUnlimited.Web/      — сайт ASP.NET Core MVC (.NET 8)
tests/PartsUnlimited.Tests/  — модульные и интеграционные тесты xUnit
.github/workflows/ci.yml          — CI на облачном раннере GitHub
.github/workflows/self-hosted.yml — CI на собственном раннере (Windows)
```

## Сборка локально

```powershell
dotnet restore PartsUnlimited.sln
dotnet build PartsUnlimited.sln -c Release
dotnet test PartsUnlimited.sln -c Release
dotnet run --project src/PartsUnlimited.Web
```

## Конвейер

1. Получение исходного кода (`actions/checkout`).
2. Установка .NET SDK 8.
3. Восстановление пакетов NuGet.
4. Сборка решения в конфигурации `Release`.
5. Запуск тестов.
6. Публикация сайта и сохранение артефакта сборки.

Сборка запускается автоматически при каждом `push` в ветку `main`.
