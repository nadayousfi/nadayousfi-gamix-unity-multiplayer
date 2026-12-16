# Pipeline Blender vers Unity (Bonnes Pratiques)

Ce document décrit la méthodologie professionnelle utilisée dans le projet **Gamix** pour concevoir, optimiser et intégrer des modèles 3D depuis **Blender** vers **Unity**.

---

## 1. Modélisation et Préparation sous Blender

- **Échelle (Scale) et Unités** : 
  - 1 unité Blender = 1 mètre dans Unity.
  - Application systématique des transformations avant export (`Ctrl + A` -> *All Transforms*).
- **Origine du Modèle (Pivot Point)** :
  - Le point d'origine (Origin) est placé à la base du modèle (aux pieds pour un personnage, au centre géométrique pour les objets statiques) pour faciliter le placement et les collisions dans Unity.
- **Topologie et Optimisation** :
  - Modélisation Low-Poly / Mid-Poly optimisée pour le temps réel.
  - Utilisation de normales recalculées proprement et marquage correct des arêtes dures/douces (*Shading Smooth / Auto Smooth*).
- **UV Mapping et Texturage** :
  - UV unwrapping propre sans chevauchement (Non-overlapping UVs).
  - Utilisation de textures PBR (Albedo, Normal, Metallic/Smoothness).

---

## 2. Exportation (Format `.fbx` ou `.gltf`)

Paramètres d'export recommandés depuis Blender :
- **Format** : `.fbx`
- **Include** : Sélection active (Selected Objects) ou hiérarchie propre.
- **Transform** : 
  - Forward: `-Z Forward`
  - Up: `Y Up`
  - Apply Scalings: `FBX All`

---

## 3. Importation et Configuration dans Unity

1. **Rangement** : Les fichiers sources `.fbx` et textures sont placés dans `Assets/Models/` et `Assets/Textures/`.
2. **Import Settings (Inspector Unity)** :
   - **Model Tab** :
     - *Scale Factor* : Réglé à `1` (si l'échelle a été correctement préparée dans Blender).
     - *Generate Colliders* : Activé si nécessaire pour les décors.
   - **Rig Tab** :
     - Configuration en *Humanoid* pour les personnages ou *Generic* pour les props/véhicules.
   - **Materials Tab** :
     - Extraction des matériaux et textures (`Extract Materials` / `Extract Textures`) pour éviter les shaders par défaut.

---
*Exemple concret appliqué dans Gamix pour garantir des performances optimales (60+ FPS) et une propreté irréprochable du pipeline graphique.*
