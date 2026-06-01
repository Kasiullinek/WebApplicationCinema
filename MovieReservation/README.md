# WebAppProject: Movie Reservation

## Opis

`WebAppProject: Movie Reservation` to aplikacja internetowa ASP.NET Core MVC do rezerwacji seansow kinowych. Użytkownik może przeglądać repertuar, wybierać dostepne terminy i rezerwować miejsca, a administrator zarządza filmami, seansami oraz zatwierdza lub odrzuca rezerwacje.

## Główne funkcje

### Użytkownik

- rejestracja i logowanie z użyciem ASP.NET Core Identity,
- przeglądanie repertuaru filmów,
- podgląd szczegołów filmu i dostępnych seansów,
- tworzenie rezerwacji miejsc,
- edycja własnych rezerwacji oczekujacych,
- anulowanie własnych rezerwacji,
- podgląd historii swoich rezerwacji.

### Administrator

- panel administracyjny dostepny tylko dla roli `Admin`,
- dodawanie, edycja i usuwanie filmow,
- dodawanie, edycja i usuwanie seansow,
- przegląd wszystkich rezerwacji,
- zatwierdzanie i odrzucanie rezerwacji,
- dashboard z podstawowymi statystykami systemu.

## Technologie

- ASP.NET Core MVC
- Razor Views
- Entity Framework Core
- ASP.NET Core Identity
- Microsoft SQL Server
- Bootstrap 5
- HTML, CSS, JavaScript

## Model danych

Aplikacja wykorzystuje relacje między następujacymi encjami:

- `UserModel` - użytkownik systemu oparty o Identity,
- `MovieModel` - film dostępny w repertuarze,
- `ScreeningModel` - termin seansu przypisany do filmu,
- `ReservationModel` - rezerwacja użytkownika na wybrany seans.

Relacje:

- jeden film może mieć wiele seansow,
- jeden seans mżze mieć wiele rezerwacji,
- jeden użytkownik może mieć wiele rezerwacji.

## Role i dane startowe

Przy uruchomieniu aplikacja:

- wykonuje migracje bazy danych,
- tworzy role `Admin` i `User`,
- dodaje przykladowe dane filmow i seansow,
- tworzy konta demonstracyjne.

### Konta demo

Administrator:

- email: `admin@example.com`
- haslo: `Admin@123`

Uzytkownik:

- email: `user@example.com`
- haslo: `User@123`

## Konfiguracja

### Wymagania

- .NET 8 SDK
- SQL Server

### Connection string

Projekt korzysta z połączenia zdefiniowanego w pliku:

- [appsettings.json](/C:/Users/bator/Pulpit/WebApplicationCinema/MovieReservation/WebAppProject/WebAppProject/appsettings.json)

Przed uruchomieniem upewnij się, że `DefaultConnection` wskazuje na działajacą instancje SQL Server.

## Uruchomienie

Z katalogu rozwiazania:

```powershell
dotnet restore
dotnet build
dotnet run --project .\WebAppProject\WebAppProject.csproj
```

Po starcie aplikacja automatycznie:

- sprawdzi migracje,
- zaktualizuje baze danych,
- doda role i przykłądowe dane.

## Struktura projektu

- `WebAppProject/Controllers` - kontrolery MVC,
- `WebAppProject/Models` - modele domenowe,
- `WebAppProject/ViewModels` - modele widokow,
- `WebAppProject/Views` - widoki Razor,
- `WebAppProject/Data` - kontekst EF Core oraz inicjalizatory danych,
- `WebAppProject/Migrations` - migracje bazy danych,
- `WebAppProject/wwwroot` - statyczne zasoby CSS, JS i obrazy.

## Przykładowy przebieg użycia

1. Użytkownik zakłada konto lub loguje sie do systemu.
2. Przegląda repertuar i wybiera film.
3. Otwiera szczególy filmu i wybiera dostępny seans.
4. Tworzy rezerwacje miejsc.
5. Administrator zatwierdza albo odrzuca rezerwacje w panelu admina.

## Uwagi

- Edytować można tylko rezerwacje w statusie `Pending`.
- Anulować mozna rezerwacje w statusie `Pending` lub `Approved`.
- System pilnuje limitu miejsc na seansie na podstawie pojemnosci sali.
