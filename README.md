# FitnessBuilder — Конструктор тренувань

WPF-застосунок для планування та відстеження тренувального процесу.  
Розроблено в рамках навчальної практики з дисципліни **Об'єктно-орієнтоване програмування**.

## Функціонал

- CRUD для вправ з фільтрацією за типом та групою м'язів
- Конструктор тренувань із зв'язком M:N (Workout ↔ Exercise)
- Режим виконання тренування з таймером та записом результатів
- Графік прогресу по вибраній вправі (LiveCharts2)
- Місячний календар тренувань
- Статистика: тоннаж, кількість тренувань, середній результат
- Пошук та фільтрація тренувань

## Технології

| Технологія | Версія |
|---|---|
| .NET | 8.0 |
| WPF | — |
| Entity Framework Core (SQLite) | 8.0 |
| CommunityToolkit.Mvvm | 8.2.2 |
| LiveCharts2 | 2.0.0-rc3 |
| Microsoft.Extensions.Hosting | 8.0 |

## Архітектура

Патерн **MVVM** із DI-контейнером (`IHost`):

```
Models/       — бізнес-сутності (Exercise, Workout, WorkoutExercise, ProgressLog)
Data/         — AppDbContext (EF Core Code First)
Services/     — ExerciseService, WorkoutService
ViewModels/   — BaseViewModel + 7 VM-екранів
Views/        — XAML UserControl для кожного екрану
```

## Запуск

1. .NET 8 SDK
2. `dotnet run --project WpfApp1`

База даних `fitness.db` створюється автоматично при першому запуску.

## Документація

Папка [`docs/`](docs/):
- `Звіт_ООП_v3.docx` — звіт з навчальної практики
- `Class-Diagram.drawio` — діаграма класів
- `ER-Diagram.drawio` — ER-діаграма БД
- `UseCase-Diagram.drawio` — діаграма варіантів використання
