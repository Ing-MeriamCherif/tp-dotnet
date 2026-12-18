# Frameworks de développement .NET : TP1, TP2 et TP3

| TP | Sujet | Emplacement |
|---|---|---|
| TP1 | ASP.NET Core MVC et systèmes de routage | dossier [`tp1/`](tp1) (réponses dans [`tp1/README.md`](tp1/README.md)) |
| TP2 et TP3 | EF Core, CRUD, deux DbContext, seed des données, MongoDB | dossier [`Cinema/`](Cinema), avec `docker-compose.yml`, `catalog.sql` et `rental.sql` |

Le TP4 (architecture en couches, LINQ et Identity) est dans un dépôt séparé : https://github.com/Ing-MeriamCherif/tp4-dotnet

## Lancer le TP1

```bash
cd tp1/ASPCoreFirstApp
dotnet run
```

## Lancer les TP2 et TP3

```bash
docker compose up -d
cd Cinema
dotnet run
```
