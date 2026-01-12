# Démarrage Rapide

## 🚀 En 5 Minutes

### 1. Prérequis
- .NET 6 SDK installé
- SQL Server installé et en cours d'exécution

### 2. Cloner/Télécharger le Projet
```bash
cd terrain
```

### 3. Restaurer les Dépendances
```bash
dotnet restore
```

### 4. Configurer la Base de Données

#### Windows
```bash
setup-db.bat
```

#### macOS/Linux
```bash
chmod +x setup-db.sh
./setup-db.sh
```

### 5. Lancer l'Application
```bash
dotnet run
```

### 6. Accéder à l'Application
- **URL:** https://localhost:5001
- **Admin Email:** admin@terrain.com
- **Admin Password:** Admin@123

## 📋 Checklist de Démarrage

- [ ] .NET 6 SDK installé
- [ ] SQL Server en cours d'exécution
- [ ] Dépendances restaurées
- [ ] Base de données créée
- [ ] Application lancée
- [ ] Accès à https://localhost:5001

## 🎯 Premiers Pas

### 1. Se Connecter en tant qu'Admin
1. Cliquez sur "Login"
2. Email: admin@terrain.com
3. Mot de passe: Admin@123

### 2. Créer un Terrain
1. Allez à "Administration" → "Tableau de Bord"
2. Cliquez sur "Ajouter un Terrain"
3. Remplissez le formulaire
4. Cliquez sur "Ajouter"

### 3. Créer un Utilisateur Normal
1. Cliquez sur "Logout"
2. Cliquez sur "Register"
3. Remplissez le formulaire
4. Cliquez sur "S'inscrire"

### 4. Créer une Réservation
1. Cliquez sur un terrain
2. Remplissez la date et l'heure
3. Cliquez sur "Ajouter au Panier"
4. Cliquez sur "Valider la Commande"

### 5. Valider la Réservation (Admin)
1. Connectez-vous en tant qu'admin
2. Allez à "Administration" → "Réservations"
3. Cliquez sur "Valider"

## 🔧 Commandes Utiles

```bash
# Lancer l'application
dotnet run

# Construire le projet
dotnet build

# Restaurer les dépendances
dotnet restore

# Créer une migration
dotnet ef migrations add NomDeLaMigration

# Appliquer les migrations
dotnet ef database update

# Nettoyer les fichiers de build
dotnet clean
```

## 🐳 Avec Docker

```bash
# Démarrer les services
docker-compose up -d

# Appliquer les migrations
docker-compose exec app dotnet ef database update

# Arrêter les services
docker-compose down
```

## 📚 Documentation

- **README.md** - Guide général
- **INSTALLATION.md** - Installation détaillée
- **CONFIGURATION.md** - Configuration
- **API_DOCUMENTATION.md** - Documentation des API
- **TESTING.md** - Guide de test
- **FAQ.md** - Questions fréquentes

## 🆘 Dépannage Rapide

### Erreur: "Connection string not found"
→ Vérifiez `appsettings.json`

### Erreur: "Cannot connect to database"
→ Vérifiez que SQL Server est en cours d'exécution

### Erreur: "Port already in use"
→ Changez le port dans `Properties/launchSettings.json`

### Erreur: "Migrations not found"
→ Exécutez `dotnet ef migrations add InitialCreate`

## 📞 Besoin d'Aide?

1. Consultez la documentation
2. Vérifiez les logs
3. Consultez la FAQ
4. Consultez la documentation .NET

## ✨ Prochaines Étapes

1. Explorez l'interface
2. Testez les fonctionnalités
3. Lisez la documentation complète
4. Personnalisez selon vos besoins
5. Déployez en production

---

**Bienvenue dans l'application de gestion de terrains de football! 🎉**
