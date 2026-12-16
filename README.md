# Projet Gamix — Portfolio Unity / C# & Backend .NET

Ce dépôt présente l'architecture technique, le code source et les bonnes pratiques mis en œuvre pour le projet **Gamix**, répondant aux exigences de qualité, de propreté du code et d'architecture multijoueur.

---

## 🚀 Structure du Dépôt

```text
c# project/
├── Gamix.Backend/      # Serveur API & Logique Serveur en C# (.NET Core)
├── Gamix.Shared/       # Modèles de données et protocoles réseau partagés
├── Gamix.Client/       # Projet client Unity (Scripts C#, architecture jeu)
│   └── Assets/Scripts/
│       ├── PlayerController.cs   # Contrôleur joueur optimisé (CharacterController)
│       └── NetworkManager.cs     # Gestionnaire de connexion multijoueur
└── BLENDER_TO_UNITY_PIPELINE.md  # Guide détaillé de l'intégration 3D (Blender -> Unity)
```

---

## 🛠️ Points Forts & Bonnes Pratiques

1. **Clean Code & Architecture Modulaire** :
   - Séparation stricte entre la logique client (Unity), la logique serveur (.NET) et les modèles partagés (`Gamix.Shared`).
   - Utilisation de principes SOLID, de classes scellées, de propriétés encapsulées et de design patterns (Singleton pour les gestionnaires globaux).

2. **Multijoueur & Réseau** :
   - Protocoles de messages structurés (`NetworkMessages.cs`) prêts pour l'intégration avec des solutions de transport réseau (WebSockets, Telepathy, Netcode for GameObjects).

3. **Pipeline Graphique & 3D (Blender -> Unity)** :
   - Pipeline documenté de bout en bout (`BLENDER_TO_UNITY_PIPELINE.md`) garantissant une échelle correcte, des pivots bien placés et une optimisation rigoureuse des meshes.

---
*Réalisé avec rigueur pour l'opportunité Gamix.*
