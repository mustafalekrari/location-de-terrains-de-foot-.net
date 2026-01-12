# Commandes Utiles

## Commandes .NET CLI

### Restauration et Construction

```bash
# Restaurer les dépendances NuGet
dotnet restore

# Construire le projet
dotnet build

# Construire en mode Release
dotnet build -c Release

# Nettoyer les fichiers de build
dotnet clean
```

### Exécution

```bash
# Lancer l'application en développement
dotnet run

# Lancer avec un port spécifique
dotnet run --urls "https://localhost:5002"

# Lancer en mode Release
dotnet run -c Release
```

### Publication

```bash
# Publier pour Windows
dotnet publish -c Release -r win-x64 -o ./publish

# Publier pour Linux
dotnet publish -c Release -r linux-x64 -o ./publish

# Publier pour macOS
dotnet publish -c Release -r osx-x64 -o ./publish

# Publier en tant que conteneur
dotnet publish -c Release -o ./publish
```

## Commandes Entity Framework Core

### Migrations

```bash
# Créer une nouvelle migration
dotnet ef migrations add NomDeLaMigration

# Créer une migration sans modifier la base de données
dotnet ef migrations add NomDeLaMigration --no-build

# Lister toutes les migrations
dotnet ef migrations list

# Supprimer la dernière migration
dotnet ef migrations remove

# Supprimer la dernière migration sans modifier la base de données
dotnet ef migrations remove --no-build

# Générer un script SQL pour une migration
dotnet ef migrations script -o migration.sql

# Générer un script SQL entre deux migrations
dotnet ef migrations script FromMigration ToMigration -o migration.sql
```

### Base de Données

```bash
# Appliquer les migrations à la base de données
dotnet ef database update

# Appliquer une migration spécifique
dotnet ef database update NomDeLaMigration

# Revenir à une migration précédente
dotnet ef database update PreviousMigration

# Supprimer la base de données
dotnet ef database drop

# Créer la base de données
dotnet ef database create

# Afficher la chaîne de connexion
dotnet ef dbcontext info
```

### Scaffolding

```bash
# Générer les modèles à partir d'une base de données existante
dotnet ef dbcontext scaffold "Server=localhost;Database=TerrainDB;Trusted_Connection=true;" Microsoft.EntityFrameworkCore.SqlServer -o Models

# Générer avec des options spécifiques
dotnet ef dbcontext scaffold "Server=localhost;Database=TerrainDB;Trusted_Connection=true;" Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir Data --context ApplicationDbContext
```

## Commandes Docker

### Construction

```bash
# Construire l'image Docker
docker build -t terrain-app .

# Construire avec un tag spécifique
docker build -t terrain-app:1.0 .

# Construire sans cache
docker build --no-cache -t terrain-app .
```

### Exécution

```bash
# Lancer un conteneur
docker run -p 5000:80 -p 5001:443 terrain-app

# Lancer en arrière-plan
docker run -d -p 5000:80 -p 5001:443 terrain-app

# Lancer avec des variables d'environnement
docker run -e ASPNETCORE_ENVIRONMENT=Production -p 5000:80 terrain-app

# Lancer avec un volume
docker run -v /path/to/data:/app/data -p 5000:80 terrain-app
```

### Docker Compose

```bash
# Démarrer les services
docker-compose up

# Démarrer en arrière-plan
docker-compose up -d

# Arrêter les services
docker-compose down

# Afficher les logs
docker-compose logs

# Afficher les logs en temps réel
docker-compose logs -f

# Exécuter une commande dans un conteneur
docker-compose exec app dotnet ef database update

# Reconstruire les images
docker-compose build

# Reconstruire sans cache
docker-compose build --no-cache
```

### Gestion des Conteneurs

```bash
# Lister les conteneurs en cours d'exécution
docker ps

# Lister tous les conteneurs
docker ps -a

# Arrêter un conteneur
docker stop container_id

# Démarrer un conteneur
docker start container_id

# Supprimer un conteneur
docker rm container_id

# Afficher les logs d'un conteneur
docker logs container_id

# Afficher les logs en temps réel
docker logs -f container_id

# Exécuter une commande dans un conteneur
docker exec -it container_id bash
```

## Commandes Git

```bash
# Initialiser un dépôt Git
git init

# Ajouter tous les fichiers
git add .

# Commiter les changements
git commit -m "Message du commit"

# Pousser vers le dépôt distant
git push origin main

# Récupérer les changements
git pull origin main

# Créer une branche
git checkout -b nom-branche

# Changer de branche
git checkout nom-branche

# Fusionner une branche
git merge nom-branche

# Afficher l'historique
git log

# Afficher les changements
git diff
```

## Commandes de Développement

### Tests

```bash
# Lancer les tests
dotnet test

# Lancer les tests avec un filtre
dotnet test --filter "TestClass"

# Lancer les tests avec un rapport de couverture
dotnet test /p:CollectCoverage=true
```

### Linting et Formatage

```bash
# Vérifier le style du code
dotnet format --verify-no-changes

# Formater le code
dotnet format

# Analyser le code
dotnet analyzers
```

### Debugging

```bash
# Lancer avec le debugger
dotnet run --debug

# Attacher le debugger
dotnet debug attach process_id
```

## Commandes de Maintenance

### Nettoyage

```bash
# Supprimer les fichiers de build
dotnet clean

# Supprimer les dépendances en cache
dotnet nuget locals all --clear

# Supprimer les conteneurs Docker inutilisés
docker container prune

# Supprimer les images Docker inutilisées
docker image prune

# Supprimer les volumes Docker inutilisés
docker volume prune
```

### Mise à Jour

```bash
# Mettre à jour les outils .NET
dotnet tool update -g dotnet-ef

# Mettre à jour les dépendances NuGet
dotnet add package PackageName --version LatestVersion

# Lister les dépendances obsolètes
dotnet outdated
```

## Commandes de Déploiement

### Préparation

```bash
# Vérifier les dépendances
dotnet restore

# Construire en mode Release
dotnet build -c Release

# Publier l'application
dotnet publish -c Release -o ./publish
```

### Déploiement

```bash
# Copier les fichiers publiés
cp -r ./publish /var/www/terrain

# Définir les permissions
chmod -R 755 /var/www/terrain

# Redémarrer le service
systemctl restart terrain
```

## Commandes Utiles Supplémentaires

```bash
# Afficher la version de .NET
dotnet --version

# Lister les SDK installés
dotnet --list-sdks

# Lister les runtimes installés
dotnet --list-runtimes

# Créer un nouveau projet
dotnet new mvc -n NomDuProjet

# Ajouter un package NuGet
dotnet add package NomDuPackage

# Supprimer un package NuGet
dotnet remove package NomDuPackage

# Afficher l'aide
dotnet help

# Afficher l'aide d'une commande
dotnet build --help
```

## Alias Utiles (Bash/Zsh)

Ajoutez à votre `.bashrc` ou `.zshrc`:

```bash
alias dotnet-restore='dotnet restore'
alias dotnet-build='dotnet build'
alias dotnet-run='dotnet run'
alias dotnet-test='dotnet test'
alias dotnet-publish='dotnet publish -c Release'
alias dotnet-clean='dotnet clean'
alias ef-migrate='dotnet ef migrations add'
alias ef-update='dotnet ef database update'
alias docker-build='docker build -t terrain-app .'
alias docker-run='docker run -p 5000:80 -p 5001:443 terrain-app'
```

## Scripts Utiles

### Script de Déploiement (deploy.sh)

```bash
#!/bin/bash
set -e

echo "Nettoyage..."
dotnet clean

echo "Restauration..."
dotnet restore

echo "Construction..."
dotnet build -c Release

echo "Publication..."
dotnet publish -c Release -o ./publish

echo "Déploiement..."
cp -r ./publish /var/www/terrain

echo "Redémarrage du service..."
systemctl restart terrain

echo "Déploiement terminé!"
```

### Script de Sauvegarde (backup.sh)

```bash
#!/bin/bash

BACKUP_DIR="/backups/terrain"
DATE=$(date +%Y%m%d_%H%M%S)

mkdir -p $BACKUP_DIR

# Sauvegarder la base de données
sqlcmd -S localhost -U sa -P YourPassword -Q "BACKUP DATABASE TerrainDB TO DISK = '$BACKUP_DIR/TerrainDB_$DATE.bak'"

# Sauvegarder les fichiers
tar -czf $BACKUP_DIR/terrain_$DATE.tar.gz /var/www/terrain

echo "Sauvegarde terminée: $BACKUP_DIR"
```
