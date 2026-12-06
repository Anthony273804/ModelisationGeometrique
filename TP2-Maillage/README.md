# TP2 – Maillage


## Contenu du dépôt

| Fichier | Rôle |
| `OffMesh.cs` | Structure de données `MeshData`, lecteur OFF `OffLoader` et composant Unity `OffMesh` |
| `MeshTools.cs` | Exercices 2 à 5 : centrage, normalisation, normales, suppression de faces, export |



## Mise en place

1. Créer un projet Unity (3D).
2. Copier les fichiers `.cs` dans `Assets/`.
3. Copier le ou les fichiers `.off` dans `Assets/StreamingAssets/` (dossier à créer s'il n'existe pas).
4. Créer un GameObject vide dans la scène et lui ajouter le composant voulu ( `OffMesh`).
5. Ajouter une `Directional Light` pour visualiser l'éclairage.
6. Lancer la scène.

`MeshFilter` et `MeshRenderer` sont ajoutés automatiquement par les scripts.



## Chargement d'un fichier OFF (`OffMesh.cs`)

### Format OFF

```
OFF
nbSommets nbFaces nbArêtes
x y z            (un sommet par ligne)
...
n i1 i2 ... in   (une face par ligne : n sommets, indices base 0)
...
```

### Structure de données

```csharp
public class MeshData
{
    public List<Vector3> vertices;   // positions des sommets
    public List<int[]>   faces;      // indices des sommets de chaque face
    public int           edgeCount;  // lu dans l'en-tête
}
```

`OffLoader.Load(path)` lit le fichier (séparateur décimal `.` via `InvariantCulture`, lignes vides et commentaires `#` ignorés) et renvoie un `MeshData`.

---

## Exercice 2 – Centre de gravité

`MeshTools.ComputeCentroid` calcule la moyenne des sommets, `MeshTools.Center` soustrait ce centre à chaque sommet. Après centrage, le centre de gravité est (0, 0, 0). Les valeurs avant et après s'affichent dans la console.

## Exercice 3 – Normalisation

`MeshTools.Normalize` divise toutes les coordonnées par la plus grande valeur absolue. Toutes les coordonnées sont alors comprises entre -1 et 1, quel que soit le maillage chargé. À appeler **après** le centrage.

## Exercice 4 – Calcul des normales

- `ComputeFaceNormals` : une normale par face, `(b - a) × (c - a)` normalisé.
- `ComputeVertexNormals` : une normale par sommet, somme des normales des faces adjacentes pondérées par l'aire, puis normalisée (rendu lisse).

Pour voir l'effet de l'éclairage : décocher `useComputedNormals` dans le composant `OffMesh` et comparer.

> Les fichiers OFF sont généralement en sens anti-horaire. Le paramètre `flipWinding` (activé par défaut) adapte l'ordre des sommets à Unity. À basculer si le modèle apparaît creux ou éclairé à l'envers.

## Exercice 5 – Export

- `RemoveRandomFaces(m, n)` : supprime `n` faces au hasard, puis les sommets devenus inutilisés (`RemoveUnusedVertices`), et ré-indexe les faces.
- `ExportOff(m, path)` : écrit un fichier `.off`.

Pour tester : cocher `exportAfterRemoval`, régler `facesToRemove` et `exportFileName`. Le fichier est écrit dans `Assets/`. L'ouvrir ensuite avec **MeshLab** : des trous apparaissent là où des faces ont été retirées.

---

## Paramètres du composant `OffMesh`

| Paramètre | Description |
|---|---|
| `fileName` | Nom du fichier dans `StreamingAssets` |
| `centerMesh` | Centrer le maillage (ex. 2) |
| `normalizeMesh` | Normaliser dans [-1, 1] (ex. 3) |
| `displayScale` | Facteur d'échelle à l'affichage |
| `useComputedNormals` | Utiliser les normales calculées (ex. 4) |
| `flipWinding` | Inverser l'orientation des triangles |
| `exportAfterRemoval` | Activer l'export d'un maillage réduit (ex. 5) |
| `facesToRemove` | Nombre de faces à supprimer avant export |
| `exportFileName` | Nom du fichier exporté |



