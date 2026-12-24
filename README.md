# Лабораторная работа №8. Тестирование в CI/CD

Проект с модульными и интеграционными тестами из лабораторной работы №2
(язык C#, фреймворк xUnit) и конвейер автоматической сборки и тестирования
**GitHub Actions**.

[![CI/CD — сборка и тестирование](https://github.com/rehsm-a11y/lab8-ci-cd/actions/workflows/ci.yml/badge.svg)](https://github.com/rehsm-a11y/lab8-ci-cd/actions/workflows/ci.yml)

## Состав проекта

- `MathLibrary/` — библиотека классов `MyMath` (реализация `Sin`, `Cos`, `Ln`,
  `Exp`, `Sqrt` без стандартных математических функций) и `MainFunction`
  (индивидуальное задание — вариант 7);
- `MathTests/` — модульные и интеграционные тесты xUnit (42 тест-кейса);
- `.github/workflows/ci.yml` — описание конвейера CI/CD;
- `Lab2.slnx` — файл решения.

## Конвейер GitHub Actions

Workflow `ci.yml` запускается автоматически при:

- `push` в ветку `main`;
- `pull_request` в ветку `main`;
- ручном запуске (`workflow_dispatch`).

Этапы конвейера:

1. **build — Сборка проекта**: установка .NET SDK 10.0, восстановление
   зависимостей (`dotnet restore`), сборка библиотеки в конфигурации Release
   (`dotnet build`).
2. **test — Тестирование (xUnit)**: выполняется после успешной сборки
   (`needs: build`), восстанавливает зависимости и собирает тестовый проект,
   запускает все тесты (`dotnet test --logger trx`) и сохраняет результаты в
   артефакт `test-results`.

## Локальный запуск

```bash
dotnet test Lab2.slnx
```

Ожидаемый результат: 42 теста пройдены, 0 ошибок.
