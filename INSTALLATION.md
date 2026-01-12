# Guide d'Installation - Application de Gestion de Terrains de Football

## Prérequis

- .NET 6 SDK (télécharger depuis https://dotnet.microsoft.com/download)
- SQL Server 2019 ou plus récent (ou SQL Server Express)
- Visual Studio 2022 ou Visual Studio Code (optionnel)

## Installation Locale

### 1. Cloner ou télécharger le projet

```bash
git clone <repository-url>
cd terrain
```

### 2. Restaurer les dépendances NuGet

```bash
dotnet restore
```

### 3. Configurer la base de données

#### Option A: Utiliser SQL Server local (Windows)

Modifiez `appsettings.Development.json`:
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TerrainDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

#### Option B: Utiliser SQL Server avec authentification

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TerrainDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;"
}
```

### 4. Créer la base de données

#### Sur Windows:
```bash
setup-db.bat
```

#### Sur macOS/Linux:
```bash
chmod +x setup-db.sh
./setup-db.sh
```

#### Ou manuellement:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Lancer l'application

```bash
dotnet run
```

L'application sera accessible à:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

## Installation avec Docker

### 1. Construire l'image Docker

```bash
docker build -t terrain-app .
```

### 2. Lancer avec docker-compose

```bash
docker-compose up -d
```

L'application sera accessible à:
- HTTP: http://localhost:5000
- HTTPS: http://localhost:5001

### 3. Initialiser la base de données

```bash
docker-compose exec app dotnet ef database update
```

## Utilisateurs par Défaut

### Administrateur
- **Email:** admin@terrain.com
- **Mot de passe:** Admin@123

### Créer un nouvel utilisateur
1. Cliquez sur "Register" dans la barre de navigation
2. Remplissez le formulaire d'inscription
3. Vous serez automatiquement assigné au rôle "User"

## Dépannage

### Erreur: "Connection string 'DefaultConnection' not found"
- Vérifiez que `appsettings.json` ou `appsettings.Development.json` contient la chaîne de connexion

### Erreur: "Cannot connect to database"
- Vérifiez que SQL Server est en cours d'exécution
- Vérifiez la chaîne de connexion
- Vérifiez les permissions d'accès à la base de données

### Erreur: "Migrations not found"
- Exécutez: `dotnet ef migrations add InitialCreate`
- Puis: `dotnet ef database update`

### Port déjà utilisé
- Modifiez le port dans `Properties/launchSettings.json`
- Ou utilisez: `dotnet run --urls "https://localhost:5002"`

## Commandes Utiles

```bash
# Restaurer les dépendances
dotnet restore

# Construire le projet
dotnet build

# Lancer en mode développement
dotnet run

# Créer une migration
dotnet ef migrations add NomDeLaMigration

# Appliquer les migrations
dotnet ef database update

# Supprimer la dernière migration
dotnet ef migrations remove

# Afficher les migrations
dotnet ef migrations list

# Publier pour la production
dotnet publish -c Release -o ./publish
```

## Configuration de Production

1. Modifiez `appsettings.json` avec votre chaîne de connexion de production
2. Définissez les variables d'environnement:
   ```bash
   set ASPNETCORE_ENVIRONMENT=Production
   ```
3. Publiez l'application:
   ```bash
   dotnet publish -c Release
   ```

## Support

Pour toute question ou problème, consultez la documentation .NET:
- https://docs.microsoft.com/en-us/dotnet/
- https://docs.microsoft.com/en-us/aspnet/core/
