# Questions Fréquemment Posées (FAQ)

## Installation & Configuration

### Q: Comment installer l'application?
**R:** Suivez le guide dans `INSTALLATION.md`. Les étapes principales sont:
1. `dotnet restore`
2. Configurer la chaîne de connexion
3. Exécuter `setup-db.bat` (Windows) ou `setup-db.sh` (macOS/Linux)
4. `dotnet run`

### Q: Quelle version de .NET est requise?
**R:** .NET 6 ou supérieur. Téléchargez depuis https://dotnet.microsoft.com/download

### Q: Puis-je utiliser une autre base de données que SQL Server?
**R:** Oui, vous pouvez modifier le provider Entity Framework Core dans `Program.cs` et `terrain.csproj`. Les options incluent PostgreSQL, MySQL, SQLite, etc.

### Q: Comment configurer la chaîne de connexion?
**R:** Modifiez `appsettings.json` ou `appsettings.Development.json`:
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TerrainDB;..."
}
```

### Q: Comment utiliser Docker?
**R:** Exécutez:
```bash
docker-compose up -d
docker-compose exec app dotnet ef database update
```

## Authentification & Utilisateurs

### Q: Quels sont les identifiants par défaut?
**R:** 
- Email: admin@terrain.com
- Mot de passe: Admin@123

### Q: Comment créer un nouvel utilisateur?
**R:** Cliquez sur "Register" et remplissez le formulaire d'inscription.

### Q: Comment changer le mot de passe d'un utilisateur?
**R:** Les utilisateurs peuvent changer leur mot de passe via leur profil. Les admins peuvent réinitialiser les mots de passe en supprimant et recréant l'utilisateur.

### Q: Comment ajouter un nouvel administrateur?
**R:** Créez un utilisateur normal, puis modifiez la base de données pour ajouter le rôle "Admin" à cet utilisateur.

### Q: Comment supprimer un utilisateur?
**R:** Allez à Administration → Utilisateurs → Supprimer

## Terrains & Réservations

### Q: Comment ajouter un nouveau terrain?
**R:** Connectez-vous en tant qu'admin, allez à Administration → Tableau de Bord → Ajouter un Terrain

### Q: Comment modifier le prix d'un terrain?
**R:** Allez à Administration → Tableau de Bord → Modifier le terrain

### Q: Comment vérifier la disponibilité d'un terrain?
**R:** L'application vérifie automatiquement la disponibilité lors de la création d'une réservation.

### Q: Comment annuler une réservation?
**R:** 
- Utilisateur: Consultez "Mes Réservations" (les réservations confirmées ne peuvent pas être annulées par l'utilisateur)
- Admin: Allez à Administration → Réservations → Annuler

### Q: Comment valider une réservation?
**R:** Allez à Administration → Réservations → Valider

### Q: Comment télécharger un reçu?
**R:** Allez à "Mes Réservations" → Télécharger

## Problèmes Courants

### Q: Erreur "Connection string 'DefaultConnection' not found"
**R:** Vérifiez que `appsettings.json` ou `appsettings.Development.json` contient la chaîne de connexion.

### Q: Erreur "Cannot connect to database"
**R:** 
1. Vérifiez que SQL Server est en cours d'exécution
2. Vérifiez la chaîne de connexion
3. Vérifiez les permissions d'accès

### Q: Erreur "Migrations not found"
**R:** Exécutez:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Q: Port déjà utilisé
**R:** Modifiez le port dans `Properties/launchSettings.json` ou utilisez:
```bash
dotnet run --urls "https://localhost:5002"
```

### Q: Erreur HTTPS
**R:** Exécutez:
```bash
dotnet dev-certs https --trust
```

### Q: Erreur de validation de formulaire
**R:** Vérifiez que tous les champs obligatoires sont remplis et que les formats sont corrects.

## Performance & Optimisation

### Q: Comment améliorer les performances?
**R:** 
1. Activez la mise en cache
2. Utilisez l'indexation de base de données
3. Optimisez les requêtes Entity Framework
4. Activez la compression GZIP

### Q: Comment ajouter la pagination?
**R:** Modifiez les contrôleurs pour utiliser `Skip()` et `Take()` avec Entity Framework Core.

### Q: Comment ajouter la recherche?
**R:** Utilisez `Where()` avec des conditions de recherche dans les contrôleurs.

## Déploiement

### Q: Comment déployer en production?
**R:** 
1. Publiez: `dotnet publish -c Release`
2. Configurez la chaîne de connexion
3. Exécutez les migrations
4. Déployez sur le serveur

### Q: Comment configurer HTTPS en production?
**R:** Obtenez un certificat SSL/TLS et configurez-le dans `appsettings.json`.

### Q: Comment configurer les sauvegardes?
**R:** Configurez les sauvegardes SQL Server et les sauvegardes de fichiers.

### Q: Comment monitorer l'application?
**R:** Utilisez Application Insights ou un autre outil de monitoring.

## Développement

### Q: Comment ajouter une nouvelle fonctionnalité?
**R:** 
1. Créez un modèle si nécessaire
2. Créez une migration
3. Créez un contrôleur
4. Créez les vues
5. Testez

### Q: Comment ajouter une nouvelle page?
**R:** Créez une nouvelle vue dans le dossier `Views` et un contrôleur correspondant.

### Q: Comment ajouter une validation personnalisée?
**R:** Utilisez les attributs de validation ou créez une validation personnalisée dans le contrôleur.

### Q: Comment ajouter des tests?
**R:** Créez un projet de test et utilisez xUnit ou NUnit.

## Sécurité

### Q: Comment sécuriser l'application?
**R:** 
1. Utilisez HTTPS
2. Validez toutes les entrées
3. Utilisez l'authentification et l'autorisation
4. Protégez contre les attaques CSRF
5. Mettez à jour les dépendances

### Q: Comment protéger les données sensibles?
**R:** Utilisez le chiffrement et les variables d'environnement pour les secrets.

### Q: Comment gérer les erreurs de sécurité?
**R:** Loggez les erreurs et alertez les administrateurs.

## Support & Aide

### Q: Où trouver de l'aide?
**R:** 
1. Consultez la documentation fournie
2. Vérifiez les logs
3. Consultez la documentation .NET officielle
4. Posez des questions sur Stack Overflow

### Q: Comment signaler un bug?
**R:** Créez un issue sur GitHub avec:
1. Les étapes pour reproduire
2. Le comportement attendu
3. Le comportement réel
4. Les messages d'erreur

### Q: Comment contribuer?
**R:** Créez une pull request avec vos modifications.

## Maintenance

### Q: Comment mettre à jour les dépendances?
**R:** Exécutez:
```bash
dotnet add package PackageName --version LatestVersion
```

### Q: Comment nettoyer les fichiers de build?
**R:** Exécutez:
```bash
dotnet clean
```

### Q: Comment réinitialiser la base de données?
**R:** Exécutez:
```bash
dotnet ef database drop
dotnet ef database update
```

### Q: Comment sauvegarder la base de données?
**R:** Utilisez SQL Server Management Studio ou les scripts de sauvegarde.

## Personnalisation

### Q: Comment changer le nom de l'application?
**R:** Modifiez le nom dans `Program.cs` et les vues.

### Q: Comment changer les couleurs?
**R:** Modifiez `wwwroot/css/site.css` ou utilisez Bootstrap.

### Q: Comment ajouter un logo?
**R:** Ajoutez l'image dans `wwwroot/images/` et référencez-la dans les vues.

### Q: Comment changer la langue?
**R:** Utilisez la localisation .NET Core.

## Autres Questions

### Q: Puis-je utiliser cette application commercialement?
**R:** Oui, selon la licence du projet.

### Q: Puis-je modifier le code?
**R:** Oui, le code est fourni pour être modifié et amélioré.

### Q: Puis-je vendre cette application?
**R:** Cela dépend de la licence. Consultez le fichier LICENSE.

### Q: Comment obtenir du support professionnel?
**R:** Contactez l'équipe de développement.

---

**Vous n'avez pas trouvé votre réponse?** Consultez la documentation complète ou posez une question sur Stack Overflow.
