# Guide de Test - Application de Gestion de Terrains

## Tests Manuels

### 1. Authentification

#### Test 1.1: Inscription d'un nouvel utilisateur
1. Accédez à http://localhost:5001
2. Cliquez sur "Register"
3. Remplissez le formulaire:
   - Prénom: Jean
   - Nom: Dupont
   - Email: jean@example.com
   - Téléphone: 0612345678
   - Mot de passe: Test@123
4. Cliquez sur "S'inscrire"
5. ✅ Vous devez être redirigé vers la page d'accueil et connecté

#### Test 1.2: Connexion
1. Cliquez sur "Logout" pour vous déconnecter
2. Cliquez sur "Login"
3. Entrez:
   - Email: jean@example.com
   - Mot de passe: Test@123
4. Cliquez sur "Se connecter"
5. ✅ Vous devez être connecté

#### Test 1.3: Connexion Admin
1. Cliquez sur "Logout"
2. Cliquez sur "Login"
3. Entrez:
   - Email: admin@terrain.com
   - Mot de passe: Admin@123
4. ✅ Vous devez voir le menu "Administration"

### 2. Gestion des Terrains (Admin)

#### Test 2.1: Créer un terrain
1. Connectez-vous en tant qu'admin
2. Cliquez sur "Administration" → "Tableau de Bord"
3. Cliquez sur "Ajouter un Terrain"
4. Remplissez le formulaire:
   - Nom: Terrain A
   - Description: Terrain de qualité
   - Localisation: Paris 15e
   - Prix par heure: 50
   - Capacité: 22
5. Cliquez sur "Ajouter"
6. ✅ Le terrain doit apparaître dans la liste

#### Test 2.2: Modifier un terrain
1. Allez à la page d'accueil
2. Cliquez sur "Modifier" sur un terrain
3. Changez le prix à 60
4. Cliquez sur "Enregistrer"
5. ✅ Le prix doit être mis à jour

#### Test 2.3: Supprimer un terrain
1. Allez à la page d'accueil
2. Cliquez sur "Supprimer" sur un terrain
3. Confirmez la suppression
4. ✅ Le terrain ne doit plus apparaître

### 3. Réservations (Utilisateur)

#### Test 3.1: Créer une réservation
1. Connectez-vous en tant qu'utilisateur normal
2. Cliquez sur un terrain
3. Remplissez le formulaire:
   - Date: Demain
   - Heure de début: 14:00
   - Heure de fin: 15:00
4. Cliquez sur "Ajouter au Panier"
5. ✅ Vous devez être redirigé vers le panier

#### Test 3.2: Consulter le panier
1. Cliquez sur "Panier" dans la navigation
2. ✅ Vous devez voir votre réservation avec le prix calculé

#### Test 3.3: Valider le panier
1. Cliquez sur "Valider la Commande"
2. ✅ Vous devez être redirigé vers "Mes Réservations"
3. ✅ La réservation doit avoir le statut "En attente"

#### Test 3.4: Consulter les réservations
1. Cliquez sur "Mes Réservations"
2. ✅ Vous devez voir toutes vos réservations

#### Test 3.5: Télécharger un reçu
1. Cliquez sur "Télécharger" sur une réservation
2. ✅ Un fichier texte doit être téléchargé

### 4. Administration des Réservations

#### Test 4.1: Valider une réservation
1. Connectez-vous en tant qu'admin
2. Allez à "Administration" → "Réservations"
3. Cliquez sur "Valider" sur une réservation en attente
4. ✅ Le statut doit passer à "Confirmée"

#### Test 4.2: Annuler une réservation
1. Cliquez sur "Annuler" sur une réservation
2. ✅ Le statut doit passer à "Annulée"

### 5. Gestion des Utilisateurs (Admin)

#### Test 5.1: Consulter les utilisateurs
1. Allez à "Administration" → "Utilisateurs"
2. ✅ Vous devez voir la liste de tous les utilisateurs

#### Test 5.2: Voir les détails d'un utilisateur
1. Cliquez sur "Détails" sur un utilisateur
2. ✅ Vous devez voir ses informations et ses réservations

#### Test 5.3: Modifier un utilisateur
1. Cliquez sur "Modifier" sur un utilisateur
2. Changez le prénom
3. Cliquez sur "Enregistrer"
4. ✅ Les modifications doivent être sauvegardées

#### Test 5.4: Supprimer un utilisateur
1. Cliquez sur "Supprimer" sur un utilisateur
2. Confirmez la suppression
3. ✅ L'utilisateur ne doit plus apparaître

### 6. Tableau de Bord Admin

#### Test 6.1: Vérifier les statistiques
1. Allez à "Administration" → "Tableau de Bord"
2. ✅ Vous devez voir:
   - Nombre total de terrains
   - Nombre total d'utilisateurs
   - Nombre total de réservations
   - Nombre de réservations en attente
   - Revenu total

## Tests de Validation

### Validation des Formulaires

#### Test 7.1: Champs obligatoires
1. Essayez de soumettre un formulaire sans remplir les champs obligatoires
2. ✅ Des messages d'erreur doivent s'afficher

#### Test 7.2: Format d'email
1. Essayez de vous inscrire avec un email invalide
2. ✅ Un message d'erreur doit s'afficher

#### Test 7.3: Longueur du mot de passe
1. Essayez de vous inscrire avec un mot de passe trop court
2. ✅ Un message d'erreur doit s'afficher

### Vérification de la Disponibilité

#### Test 8.1: Créneau occupé
1. Créez une réservation pour un créneau
2. Essayez de créer une autre réservation au même créneau
3. ✅ Un message d'erreur doit s'afficher

## Tests de Sécurité

### Test 9.1: Accès non autorisé
1. Essayez d'accéder à /Admin/Dashboard sans être connecté
2. ✅ Vous devez être redirigé vers la page de connexion

### Test 9.2: Accès utilisateur normal
1. Connectez-vous en tant qu'utilisateur normal
2. Essayez d'accéder à /Admin/Dashboard
3. ✅ Vous devez recevoir une erreur d'accès refusé

### Test 9.3: Modification d'URL
1. Essayez de modifier l'ID dans l'URL pour accéder à une réservation d'un autre utilisateur
2. ✅ Vous devez recevoir une erreur d'accès refusé

## Checklist de Déploiement

- [ ] Base de données créée et migrations appliquées
- [ ] Utilisateur admin créé
- [ ] Chaîne de connexion configurée
- [ ] HTTPS activé en production
- [ ] Variables d'environnement définies
- [ ] Logs configurés
- [ ] Sauvegardes configurées
- [ ] Monitoring activé
- [ ] Tests manuels réussis
- [ ] Documentation à jour

## Rapports de Bugs

Si vous trouvez un bug, veuillez noter:
1. Les étapes pour reproduire
2. Le comportement attendu
3. Le comportement réel
4. Les messages d'erreur
5. L'environnement (OS, navigateur, etc.)
