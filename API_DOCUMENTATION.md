# Documentation des Contrôleurs

## HomeController

### Index
- **Route:** GET /
- **Description:** Affiche la liste des terrains disponibles
- **Authentification:** Non requise
- **Réponse:** Vue avec liste des terrains

## TerrainsController

### Index
- **Route:** GET /Terrains
- **Description:** Affiche tous les terrains actifs
- **Authentification:** Non requise

### Details
- **Route:** GET /Terrains/Details/{id}
- **Description:** Affiche les détails d'un terrain
- **Authentification:** Non requise

### Create (GET)
- **Route:** GET /Terrains/Create
- **Description:** Affiche le formulaire de création
- **Authentification:** Admin uniquement

### Create (POST)
- **Route:** POST /Terrains/Create
- **Description:** Crée un nouveau terrain
- **Authentification:** Admin uniquement
- **Paramètres:** Name, Description, Location, PricePerHour, Capacity

### Edit (GET)
- **Route:** GET /Terrains/Edit/{id}
- **Description:** Affiche le formulaire de modification
- **Authentification:** Admin uniquement

### Edit (POST)
- **Route:** POST /Terrains/Edit/{id}
- **Description:** Modifie un terrain existant
- **Authentification:** Admin uniquement

### Delete (GET)
- **Route:** GET /Terrains/Delete/{id}
- **Description:** Affiche la confirmation de suppression
- **Authentification:** Admin uniquement

### Delete (POST)
- **Route:** POST /Terrains/Delete/{id}
- **Description:** Supprime un terrain (soft delete)
- **Authentification:** Admin uniquement

## ReservationsController

### MyReservations
- **Route:** GET /Reservations/MyReservations
- **Description:** Affiche les réservations de l'utilisateur connecté
- **Authentification:** Requise

### Create (GET)
- **Route:** GET /Reservations/Create?terrainId={id}
- **Description:** Affiche le formulaire de réservation
- **Authentification:** Requise

### Create (POST)
- **Route:** POST /Reservations/Create
- **Description:** Ajoute une réservation au panier
- **Authentification:** Requise
- **Paramètres:** terrainId, reservationDate, startTime, endTime

### Cart
- **Route:** GET /Reservations/Cart
- **Description:** Affiche le panier de l'utilisateur
- **Authentification:** Requise

### Checkout
- **Route:** POST /Reservations/Checkout
- **Description:** Valide le panier et crée les réservations
- **Authentification:** Requise

### Receipt
- **Route:** GET /Reservations/Receipt/{id}
- **Description:** Affiche le reçu d'une réservation
- **Authentification:** Requise (propriétaire ou admin)

### DownloadReceipt
- **Route:** GET /Reservations/DownloadReceipt/{id}
- **Description:** Télécharge le reçu en format texte
- **Authentification:** Requise (propriétaire ou admin)

### RemoveFromCart
- **Route:** GET /Reservations/RemoveFromCart/{terrainId}
- **Description:** Supprime un article du panier
- **Authentification:** Requise

## AdminController

### Dashboard
- **Route:** GET /Admin/Dashboard
- **Description:** Affiche le tableau de bord administrateur
- **Authentification:** Admin uniquement

### Users
- **Route:** GET /Admin/Users
- **Description:** Affiche la liste des utilisateurs
- **Authentification:** Admin uniquement

### UserDetails
- **Route:** GET /Admin/UserDetails/{id}
- **Description:** Affiche les détails d'un utilisateur
- **Authentification:** Admin uniquement

### EditUser (GET)
- **Route:** GET /Admin/EditUser/{id}
- **Description:** Affiche le formulaire de modification d'utilisateur
- **Authentification:** Admin uniquement

### EditUser (POST)
- **Route:** POST /Admin/EditUser/{id}
- **Description:** Modifie les informations d'un utilisateur
- **Authentification:** Admin uniquement

### DeleteUser (GET)
- **Route:** GET /Admin/DeleteUser/{id}
- **Description:** Affiche la confirmation de suppression
- **Authentification:** Admin uniquement

### DeleteUser (POST)
- **Route:** POST /Admin/DeleteUser/{id}
- **Description:** Supprime un utilisateur
- **Authentification:** Admin uniquement

### Reservations
- **Route:** GET /Admin/Reservations
- **Description:** Affiche toutes les réservations
- **Authentification:** Admin uniquement

### ReservationDetails
- **Route:** GET /Admin/ReservationDetails/{id}
- **Description:** Affiche les détails d'une réservation
- **Authentification:** Admin uniquement

### ConfirmReservation
- **Route:** POST /Admin/ConfirmReservation/{id}
- **Description:** Valide une réservation en attente
- **Authentification:** Admin uniquement

### CancelReservation
- **Route:** POST /Admin/CancelReservation/{id}
- **Description:** Annule une réservation
- **Authentification:** Admin uniquement

## Identity Pages

### Login
- **Route:** GET/POST /Identity/Account/Login
- **Description:** Page de connexion

### Register
- **Route:** GET/POST /Identity/Account/Register
- **Description:** Page d'inscription

### Logout
- **Route:** POST /Identity/Account/Logout
- **Description:** Déconnexion

### Manage
- **Route:** GET /Identity/Account/Manage
- **Description:** Gestion du profil utilisateur
