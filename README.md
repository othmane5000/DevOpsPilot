<div align="center">

# DevOpsPilot

**Surveiller, alerter et diagnostiquer les serveurs avec l'aide de l'IA**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-18-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-base%20de%20données-2496ED?logo=docker&logoColor=white)
![Gemini](https://img.shields.io/badge/IA-Gemini-8E75B2?logo=googlegemini&logoColor=white)
![Statut](https://img.shields.io/badge/statut-prototype-orange)

</div>

![Tableau de bord](docs/dashboard.png)

## Le problème
Une panne détectée tard coûte du temps. DevOpsPilot mesure l'état d'une machine, signale une anomalie et propose des pistes de diagnostic.

## Fonctionnalités
- Agent .NET qui mesure la mémoire et le disque toutes les 5 secondes
- Incident créé automatiquement au-delà de 90 % de mémoire
- Tableau de bord web actualisé automatiquement
- Diagnostic assisté par IA
- Résolution des incidents en un clic

## Architecture

```mermaid
flowchart LR
    A[Agent .NET] -->|HTTPS| B[API ASP.NET Core]
    B --> C[(PostgreSQL)]
    D[Tableau de bord] <--> B
    B -->|incident et mesures| E[API Gemini]
```

## Démarrage rapide

**Prérequis :** .NET 10, Docker, `dotnet-ef` et une clé API Gemini.

```powershell
docker run --name devopspilot-db -e POSTGRES_PASSWORD=<motdepasse> -e POSTGRES_DB=devopspilot -p 127.0.0.1:5432:5432 -v devopspilot-data:/var/lib/postgresql -d postgres:18

cd DevOpsPilot
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=devopspilot;Username=postgres;Password=<motdepasse>"
dotnet user-secrets set "Gemini:ApiKey" "<cle>"
dotnet ef database update
dotnet run --launch-profile https
```

Dans un second terminal, depuis la racine :

```powershell
Invoke-RestMethod -Method Post -Uri https://localhost:7226/api/servers -ContentType "application/json" -Body '{"name":"Mon serveur","ipAddress":"127.0.0.1"}'
dotnet run --project DevOpsPilot.Agent
```

Ouvrir ensuite https://localhost:7226

## API

| Méthode | Route | Rôle |
|---|---|---|
| GET, POST | `/api/servers` | Lister ou ajouter un serveur |
| POST | `/api/agent/metrics` | Recevoir une mesure |
| GET | `/api/agent/metrics/latest` | Lire la dernière mesure |
| GET | `/api/incidents` | Lister les incidents |
| POST | `/api/incidents/{id}/resolve` | Résoudre un incident |
| POST | `/api/incidents/{id}/diagnosis` | Demander un diagnostic |

## Limites actuelles
- Aucune authentification : usage local uniquement
- L'agent se rattache au premier serveur enregistré
- Le diagnostic de l'IA est une piste à vérifier, pas une certitude

## Feuille de route
- [ ] Tests unitaires et d'intégration
- [ ] Authentification et clés d'agent
- [ ] Docker Compose
- [ ] Centralisation des logs
