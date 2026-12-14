# Représentation volumique sous Unity

TP de représentation volumique par énumération spatiale et surfaces implicites discrètes (Unity, C#).

Une forme est décrite par une fonction de potentiel : positif à l'intérieur, 0 sur la surface, négatif à l'extérieur. Une grille de cubes stocke ce potentiel, et chaque cube est affiché si son potentiel dépasse un seuil.

## Contenu

| Fichier | Rôle | Exercices |
|---|---|---|
| `ImplicitShape.cs` | Classe de base d'une forme (fonction de potentiel + boîte englobante) | 1 |
| `SphereShape.cs` | Sphère | 1, 2 |
| `VoxelGrid.cs` | Grille de cubes, boîte englobante, opérateurs, résolution, sculpture | 1 à 4, 6 |
| `SculptTool.cs` | Outil d'ajout / retrait de matière | 6 |

Un fichier par classe : Unity exige que le nom du fichier soit identique à celui du composant.

## Installation

1. Copier les fichiers `.cs` dans le dossier `Assets/` du projet.
2. Attendre la compilation. En cas d'erreur, elle s'affiche dans la Console et bloque tous les scripts.

## Mise en place de la scène

1. Créer deux GameObjects vides et leur ajouter `SphereShape`. Régler `radius` et les positions.
2. Créer un GameObject vide « Grille » avec le composant `VoxelGrid`.
3. Glisser les deux sphères dans la liste `shapes` de la grille.
4. Optionnel : renseigner `cubeMaterial`.
5. Lancer Play : les cubes apparaissent.

## Paramètres de `VoxelGrid`

| Paramètre | Effet |
|---|---|
| `shapes` | Liste des formes. La boîte englobante les contient toutes (Ex. 2). |
| `op` | Opérateur : `Union`, `Intersection` ou `Difference` (Ex. 3). |
| `cubeSize` | Côté d'un cube. Plus petit = meilleure résolution (Ex. 4). |
| `padding` | Marge autour de la boîte englobante. |
| `threshold` | Seuil de visibilité d'un cube. |
| `liveUpdate` | Recalcule la grille depuis les formes à chaque frame. À désactiver pour sculpter. |

### Opérateurs

Les opérateurs combinent les potentiels :

- Union : `max(a, b)`
- Intersection : `min(a, b)`
- Différence : `min(a, -b)`

## Outil de sculpture (Ex. 6)

1. Créer une sphère Unity et supprimer son *Sphere Collider*.
2. Lui ajouter `SculptTool`, puis glisser la grille dans le champ `grid`.
3. Régler `depth` pour qu'il soit proche de la distance caméra-grille.

L'échelle de la sphère donne le rayon d'action (rayon = échelle / 2).

| Commande | Action |
|---|---|
| Clic gauche | Ajoute de la matière |
| Clic droit | Enlève de la matière |
| Molette | Éloigne ou rapproche l'outil de la caméra |

`strength` règle la vitesse. `SculptTool` désactive `liveUpdate` au démarrage, sinon la sculpture serait écrasée par les formes.

## Limites

- Un GameObject par cube : rester sous environ 30×30×30 cubes pour garder une bonne fluidité. Un garde-fou à 60 000 cubes affiche un avertissement.
- Les cubes n'ont pas de collider.
- `Input.GetMouseButton` nécessite *Project Settings > Player > Active Input Handling* sur « Both » si le nouveau Input System est actif.

## Dépannage

| Problème | Piste |
|---|---|
| Composant introuvable | Nom de fichier différent du nom de classe, ou erreur de compilation. |
| L'outil ne fait rien | L'outil n'est pas dans la boîte de la grille : ajuster `depth` et `padding`. |
| Erreur sur `Input` | Passer *Active Input Handling* sur « Both ». |
| La sculpture disparaît | Vérifier que `liveUpdate` est décoché. |
| Rendu trop lent | Augmenter `cubeSize`. |
