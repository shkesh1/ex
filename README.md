# Информационная система турфирмы

Репозиторий содержит полный комплект артефактов по задаче автоматизации процесса оформления заявок на тур:

1. **UML/DrawIO-диаграммы**:
   - диаграмма вариантов использования;
   - диаграмма последовательностей (сценарий "Оформление заявки");
   - логическая модель данных;
   - физическая модель данных.
2. **Скрипт БД для MS SQL Server** (`CREATE TABLE`, ключи, ограничения, индексы).
3. **Приложение на C#/.NET 8 (Windows Forms + EF Core + SQL Server)**:
   - оформление новой заявки;
   - просмотр заявок по выбранному туру;
   - экспорт списка заявок по туру в текстовый файл.
4. **Тест-кейсы и протокол тестирования**.

---

## Структура проекта

```text
.
├── database
│   └── create-tour-agency-db.sql
├── docs
│   ├── diagrams
│   │   ├── use-case-tour-agency.drawio
│   │   ├── sequence-tour-request.drawio
│   │   ├── logical-data-model.drawio
│   │   └── physical-data-model.drawio
│   └── testing
│       ├── test-cases.md
│       └── test-report.md
└── src
    └── TourAgency.WinForms
        ├── TourAgency.WinForms.csproj
        ├── Program.cs
        ├── MainForm.cs
        ├── appsettings.json
        ├── Data
        │   └── TourAgencyContext.cs
        ├── Models
        │   ├── BookingRequest.cs
        │   ├── BookingStatus.cs
        │   ├── Client.cs
        │   ├── Country.cs
        │   ├── Manager.cs
        │   ├── Organizer.cs
        │   └── Tour.cs
        └── Services
            ├── BookingService.cs
            └── TourRequestDto.cs
```

---

## 1) Диаграммы DrawIO

Файлы находятся в `docs/diagrams`.

- `use-case-tour-agency.drawio` — акторы и варианты использования системы турфирмы.
- `sequence-tour-request.drawio` — последовательность взаимодействий для основного потока "Оформление заявки на организацию тура", включая ветки успеха/отказа.
- `logical-data-model.drawio` — логическая модель данных на уровне сущностей и связей.
- `physical-data-model.drawio` — физическая модель таблиц SQL Server с ключами и ограничениями.

---

## 2) База данных (MS SQL Server)

Скрипт: `database/create-tour-agency-db.sql`.

Что создается:
- база `TourAgencyDb` (при отсутствии);
- таблицы:
  - `Countries`,
  - `Organizers`,
  - `Managers`,
  - `Clients`,
  - `Tours`,
  - `BookingRequests`;
- первичные/внешние ключи;
- `CHECK`-ограничения (`Capacity`, `Age`, `Status`);
- уникальные ограничения;
- индексы для ускорения выборок по турам и статусам заявок.

---

## 3) WinForms приложение (.NET 8 + EF Core + MSSQL)

Проект: `src/TourAgency.WinForms`.

### Ключевые функции

1. **Оформление новой заявки**
   - выбор тура;
   - ввод данных клиента;
   - валидация обязательных полей;
   - проверка условий для зарубежного тура (обязателен загранпаспорт);
   - автоустановка статуса (`Approved` / `Rejected`) по доступности мест.

2. **Просмотр заявок по выбранному туру**
   - загрузка списка заявок в таблицу `DataGridView`.

3. **Экспорт заявок в текстовый файл**
   - выгрузка в `.txt` с информацией по каждой заявке.

### Технологии

- `net8.0-windows`
- Windows Forms
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`

### Настройка подключения

Строка подключения задается в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "TourAgencyDb": "Server=localhost;Database=TourAgencyDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

## 4) Тестирование

Материалы тестирования:
- `docs/testing/test-cases.md` — полный набор тест-кейсов по основному функционалу;
- `docs/testing/test-report.md` — протокол прохождения тест-кейсов и выявленные замечания.

---

## Примечание по сборке в облачном Linux-окружении

Проект ориентирован на **Windows Forms** (`net8.0-windows`) и предназначен для запуска на Windows с установленным .NET 8 SDK.
В текущем Linux-окружении облачного агента отсутствует `dotnet`, поэтому фактический запуск/GUI-тест не выполнялся; функциональное тестирование оформлено как тест-кейсы и протокол ручной проверки.
