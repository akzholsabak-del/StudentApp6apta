# StudentApp — 6 апта: іздеу, пагинация және қауіпсіз файл жүктеу

**Автор:** Ақжол Биболат, ИСК-241
**Университет:** Абай атындағы Қазақ ұлттық педагогикалық университеті, «Ақпараттық жүйелер және жасанды интеллект» кафедрасы
**GitHub:** https://github.com/akzholsabak-del/StudentApp

ASP.NET Core MVC қосымшасында студенттер тізіміне **серверлік іздеу**, **пагинация (әр бетте 5 жазба)** және
студент профиліне **қауіпсіз аватар жүктеу** мүмкіндіктері қосылды.

## Технологиялар

- .NET 8, ASP.NET Core MVC (Razor)
- Entity Framework Core 8 + SQL Server (LocalDB)
- Bootstrap 5 (CDN арқылы)

## Іске қосу қадамдары

1. Visual Studio 2022-де `StudentApp.csproj` (немесе папканы) ашыңыз.
2. `appsettings.json` ішіндегі `DefaultConnection` жолын өз SQL Server-іңізге сәйкестендіріңіз
   (әдепкіде LocalDB: `(localdb)\mssqllocaldb`).
3. Миграцияларды қолданыңыз (төмендегі нұсқаның бірін таңдаңыз):
   - **Package Manager Console:** `Update-Database`
   - **Терминал:** `dotnet ef database update`
   - Қосымша іске қосылғанда `Program.cs` миграцияларды **автоматты түрде** қолданады (`Database.MigrateAsync()`)
     және дерекқор бос болса, 12 тест студентін қосады (3 бет: 5 + 5 + 2).
4. Жобаны іске қосыңыз (`F5` немесе `dotnet run`). Бастапқы бет — `/Students`.

## Миграциялар

| Файл | Мазмұны |
|------|---------|
| `Migrations/20261201120000_InitialCreate.cs` | `Students` кестесі (Id, FirstName, LastName, Specialty) |
| `Migrations/20261203120000_AddProfileImagePath.cs` | `Students.ProfileImagePath` — `nvarchar(260)`, **nullable** |

Өзіңіздің 5 апта жобаңызға қосу үшін: модельге `ProfileImagePath` қосыңыз да,
`Add-Migration AddProfileImagePath` және `Update-Database` орындаңыз.

## Орындалған жұмыстар

| Талап | Іске асыру | Файл |
|-------|-----------|------|
| `ProfileImagePath` өрісі (nullable) + миграция | `string? ProfileImagePath`, `AddProfileImagePath` миграциясы | `Models/Student.cs`, `Migrations/` |
| Бір `searchString` арқылы іздеу (аты, тегі, мамандығы) | `Where(... Contains ...)`, алдымен `Trim`, бос жол болса барлық жазба | `Controllers/StudentsController.cs` → `Index` |
| Пагинация (5 жазба) | `OrderBy(s => s.Id).Skip(...).Take(5)`, `TotalPages` есептеледі | `StudentsController.Index`, `ViewModels/StudentListViewModel.cs` |
| Бет нөмірі ≥ 1 | `Math.Clamp(pageNumber, 1, totalPages)` | `StudentsController.Index` |
| Іздеу параметрін сақтау | `asp-route-searchString` барлық бет сілтемелерінде | `Views/Students/Index.cshtml` |
| Форма | `enctype="multipart/form-data"`, `accept="image/jpeg,image/png"` | `Views/Students/Create.cshtml`, `Edit.cshtml`, `_StudentFields.cshtml` |
| Файлды тексеру | өлшемі ≤ 2 МБ, `.jpg/.jpeg/.png`, `Content-Type`, файл сигнатурасы; қате → `ModelState` | `Services/AvatarStorageService.cs` |
| Файлды сақтау | `Directory.CreateDirectory`, атауы `Guid`, дерекқорда салыстырмалы жол | `AvatarStorageService.SaveAsync` |
| Нәтижені көрсету | сурет бар болса — `<img>`, жоқ болса — аты-жөнінің бас әріптері | `Views/Shared/_Avatar.cshtml` |

## Қауіпсіздік шаралары

1. **Сервер жағындағы тексеру.** `accept` атрибуты тек браузерге кеңес; сервер өлшемді, кеңейтімді, `Content-Type` пен файлдың алғашқы байттарын (JPEG: `FF D8 FF`, PNG: `89 50 4E 47 0D 0A 1A 0A`) тексереді.
   Сондықтан `.png` деп өзгертілген мәтін немесе скрипт файлы қабылданбайды.
2. **Клиент жіберген атау сақталмайды.** Жаңа атау — `Guid` + тексерілген кеңейтім (path traversal және атаулардың қайталануынан қорғау).
3. **Қате болса студент сақталмайды.** Валидация `ModelState`-ке жазылады, форма қайта көрсетіледі. Дерекқорға жазу сәтсіз болса, жүктелген файл жойылады.
4. **Өңдеу кезінде ескі жол дерекқордан алынады**, жасырын өріске сенілмейді (жолды қолдан өзгерту мүмкін емес).
5. **Орындалатын скрипттерге тыйым.** Тізімде жоқ кеңейтімдер қабылданбайды, сонымен қатар `Program.cs` ішіндегі middleware `/uploads/` астынан тек `.jpg/.jpeg/.png` береді (қалғаны — 404) және `X-Content-Type-Options: nosniff` қосады.
6. **Антифорджери токен** (`ValidateAntiForgeryToken`) барлық POST әрекеттерінде.
7. Ескі аватар жаңасымен ауыстырылғанда немесе студент жойылғанда файл дискіден де жойылады.

> Ескерту: өндірістік жүйеде файлдарды `wwwroot` сыртында сақтап, арнайы әрекет арқылы беру қауіпсіздеу.

## Тестілеу

`TestFiles/` бумасында дайын тест файлдары бар. Скриншоттар `docs/screenshots/` бумасына қойылады.

| № | Сценарий | Қадамдар | Күтілетін нәтиже | Скриншот |
|---|----------|----------|------------------|----------|
| 1 | Іздеу | `Index` бетінде «жасанды» деп іздеу | Тек мамандығы «Жасанды интеллект» студенттері көрінеді | `01-search.png` |
| 2 | Бос нәтиже | «qqqqq» деп іздеу | «Ештеңе табылмады» хабарламасы | `02-empty-result.png` |
| 3 | 1-бет | Іздеусіз тізімді ашу | 5 жазба, пагинация 1-2-3 | `03-page-1.png` |
| 4 | 2-бет + параметр сақталуы | «ақпараттық» деп іздеп / іздеусіз «2» бетін ашу | 2-бет ашылады, мекенжайда `searchString` сақталады | `04-page-2.png` |
| 5 | Дұрыс сурет | `01-valid-avatar.png` жүктеп студент қосу | Профильде және тізімде сурет көрінеді | `05-valid-avatar.png` |
| 6 | Рұқсат етілмеген кеңейтім | `04-wrong-extension.gif` немесе `06-script.php` | Қате хабарлама, студент сақталмайды | `06-wrong-extension.png` |
| 7 | Өлшем шегі | `03-too-large.jpg` (≈ 3 МБ) | «Файл өлшемі 2 МБ-тан аспауы тиіс», студент сақталмайды | `07-size-limit.png` |
| 8 | Жалған сурет (қосымша) | `05-fake-image.png` | «Файл мазмұны кеңейтіміне сәйкес келмейді» | `08-fake-content.png` |

## Қысқа қорытынды

**Техникалық мәселе:** `IFormFile` және `accept` атрибуты файлдың қауіпсіздігін дәлелдемейді — кеңейтім мен `Content-Type` клиент жағынан өзгертіледі.
**Шешім:** серверде бірнеше қабатты тексеру жасалды (өлшем, кеңейтімдер тізімі, `Content-Type`, файл сигнатурасы), файл атауы `Guid` арқылы қайта жасалады және `/uploads/` астынан тек сурет файлдары беріледі.

## Жоба құрылымы

```
StudentApp/
├── Controllers/StudentsController.cs
├── Data/ApplicationDbContext.cs, DbSeeder.cs
├── Migrations/ (InitialCreate, AddProfileImagePath, ModelSnapshot)
├── Models/Student.cs
├── Services/IAvatarStorageService.cs, AvatarStorageService.cs
├── ViewModels/ (StudentFormViewModel, StudentListViewModel, AvatarViewModel)
├── Views/Students/ (Index, Create, Edit, Details, Delete, _StudentFields)
├── Views/Shared/ (_Layout, _Avatar)
├── wwwroot/ (css, uploads/avatars)
├── TestFiles/  — тест файлдары
├── docs/screenshots/  — скриншоттар
└── Program.cs, appsettings.json
```
