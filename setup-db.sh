#!/bin/bash

echo "Restauration des dépendances..."
dotnet restore

echo "Création des migrations..."
dotnet ef migrations add InitialCreate

echo "Mise à jour de la base de données..."
dotnet ef database update

echo "Base de données configurée avec succès!"
