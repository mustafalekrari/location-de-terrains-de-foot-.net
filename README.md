# Application de Gestion de Réservation de Terrains de Football

Une application web .NET 6 pour gérer les réservations de terrains de football.

## Fonctionnalités

### Pour les Utilisateurs Normaux
- Consulter la liste des terrains disponibles
- Réserver un terrain pour une heure spécifique
- Ajouter des réservations au panier
- Valider le panier pour confirmer les réservations
- Consulter l'historique de ses réservations
- Télécharger les reçus de réservation

### Pour les Administrateurs
- Tableau de bord avec statistiques
- Gérer les terrains (ajouter, modifier, supprimer)
- Gérer les utilisateurs (consulter, modifier, supprimer)
- Gérer les réservations (valider, annuler)
- Consulter les détails des réservations

## Configuration

### Prérequis
- .NET 6 SDK
- SQL Server (local ou distant)

### Installation

1. **Restaurer les dépendances NuGet**
```bash
dotnet restore
```

2. **Configurer la chaîne de connexion**
Modifiez `appsettings.json` ou `appsettings.Development.json` avec votre chaîne de connexion SQL Server :
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TerrainDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

3. **Créer la base de données**
```bash
dotnet ef database update
```

4. **Lancer l'application**
```bash
dotnet run
```

L'application sera accessible à `https://localhost:5001`

## Utilisateurs par Défaut

### Admin
- **Email:** admin@terrain.com
- **Mot de passe:** Admin@123

## Structure du Projet

```
├── Controllers/          # Contrôleurs MVC
├── Models/              # Modèles de données
├── Views/               # Vues Razor
├── Data/                # Contexte Entity Framework
├── Program.cs           # Configuration de l'application
└── appsettings.json     # Configuration
```

## Modèles de Données

### Terrain
- Id, Name, Description, Location, PricePerHour, Capacity, IsActive

### Reservation
- Id, TerrainId, UserId, ReservationDate, StartTime, EndTime, TotalPrice, Status

### ApplicationUser
- Hérite de IdentityUser avec FirstName, LastName, PhoneNumber

## Rôles

- **Admin:** Accès complet à l'administration
- **User:** Accès utilisateur normal (réservations)

## Notes

- Les réservations en attente doivent être validées par un administrateur
- Les terrains supprimés sont marqués comme inactifs (soft delete)
- Les reçus peuvent être téléchargés en format texte
