# DevOpsPilot

Prototype de supervision avec alertes et diagnostic assisté par IA.

## Fonctionnalités
- Agent .NET qui mesure la mémoire et le disque
- API ASP.NET Core et PostgreSQL
- Incident créé quand la mémoire dépasse 90 %
- Tableau de bord web et diagnostic avec Gemini

## Lancement
Prérequis : .NET 10, Docker, l'outil dotnet-ef et une clé Gemini.

```powershell
docker run --name devopspilot-db -e POSTGRES_PASSWORD=<motdepasse> -e POSTGRES_DB=devopspilot -p 127.0.0.1:5432:5432 -v devopspilot-data:/var/lib/postgresql -d postgres:18
cd DevOpsPilot
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=devopspilot;Username=postgres;Password=<motdepasse>"
dotnet user-secrets set "Gemini:ApiKey" "<cle>"
dotnet ef database update
dotnet run --launch-profile https
```

Dans un second terminal, depuis la racine : `dotnet run --project DevOpsPilot.Agent`

Créer un serveur avec `POST /api/servers`, puis ouvrir https://localhost:7226

## Limites actuelles
Sans authentification : usage local uniquement. L'agent se rattache au premier serveur enregistré.

## Prochaines étapes
Authentification, tests, Docker Compose, logs.