# Internal Order Management

Mit dieser Webanwendung erfassen und verwalten Mitarbeiter interne Bestellungen. Jede Bestellung erhält eine Auftragsnummer und wird einer Abteilung zugeordnet. Der Status zeigt den Fortschritt von „Neu“ bis „Erledigt“.

## Technik

C# · ASP.NET Core MVC (.NET 8) · Entity Framework Core · SQL Server

## Lokal starten

Unter Windows werden das .NET 8 SDK und SQL Server Express LocalDB benötigt.

```powershell
dotnet run --project InternalOrderManagement
```

Die im Terminal angezeigte Adresse öffnen und über `/Auth/Register` ein Konto erstellen. Beim ersten Start legt die Anwendung die Datenbank mit den EF-Core-Migrationen an und lädt Beispieldaten.

Für eine andere SQL-Server-Instanz lässt sich die Verbindung über die Umgebungsvariable `ConnectionStrings__DefaultConnection` konfigurieren.
