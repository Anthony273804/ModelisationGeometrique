using System.Collections.Generic;
using UnityEngine;

public enum CsgOperator { Union, Intersection, Difference }

/// Grille de cubes (énumération spatiale). Chaque cube stocke un potentiel ;
/// il est affiché si potentiel > seuil.
public class VoxelGrid : MonoBehaviour
{
    [Header("Formes (Ex. 2)")]
    public List<ImplicitShape> shapes = new List<ImplicitShape>();

    [Header("Opérateur (Ex. 3)")]
    public CsgOperator op = CsgOperator.Union;

    [Header("Résolution (Ex. 4)")]
    [Min(0.02f)] public float cubeSize = 0.2f;   // plus petit = plus de cubes
    public float padding = 0.5f;                  // marge autour de la boîte englobante (utile pour la sculpture)

    [Header("Affichage")]
    public float threshold = 0f;
    public Material cubeMaterial;

    [Tooltip("Recalcule les potentiels à partir des formes à chaque frame. " +
             "À désactiver quand on sculpte (Ex. 6).")]
    public bool liveUpdate = true;

    public float[,,] Potentials { get; private set; }

    Renderer[,,] renderers;
    bool[,,] visible;
    Vector3 origin;
    Vector3Int count;
    float builtCubeSize;
    int builtShapeCount;

    const int MaxCubes = 60000;

    void Start()
    {
        Build();
    }

    void Update()
    {
        // Changement de résolution ou de nombre de formes -> on reconstruit la grille
        if (!Mathf.Approximately(cubeSize, builtCubeSize) || shapes.Count != builtShapeCount)
            Build();
        else if (liveUpdate)
            Evaluate();
    }

    // ---------- Ex. 1 : boîte englobante + subdivision ----------
    [ContextMenu("Rebuild")]
    public void Build()
    {
        // Détruire d'anciens cubes
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        builtCubeSize = cubeSize;
        builtShapeCount = shapes.Count;
        if (shapes.Count == 0) return;

        // Boîte qui englobe toutes les formes (Ex. 2)
        Bounds box = shapes[0].WorldBounds();
        for (int i = 1; i < shapes.Count; i++) box.Encapsulate(shapes[i].WorldBounds());
        box.Expand(padding * 2f);

        // Subdivision de la boîte en cubes de côté cubeSize
        count = new Vector3Int(
            Mathf.Max(1, Mathf.CeilToInt(box.size.x / cubeSize)),
            Mathf.Max(1, Mathf.CeilToInt(box.size.y / cubeSize)),
            Mathf.Max(1, Mathf.CeilToInt(box.size.z / cubeSize)));

        long total = (long)count.x * count.y * count.z;
        if (total > MaxCubes)
        {
            Debug.LogWarning($"Trop de cubes ({total}). Augmente cubeSize.");
            return;
        }

        origin = box.min;
        Potentials = new float[count.x, count.y, count.z];
        renderers = new Renderer[count.x, count.y, count.z];
        visible = new bool[count.x, count.y, count.z];

        for (int x = 0; x < count.x; x++)
        for (int y = 0; y < count.y; y++)
        for (int z = 0; z < count.z; z++)
        {
            GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(c.GetComponent<Collider>());
            c.transform.SetParent(transform, true);
            c.transform.position = CellCenter(x, y, z);
            c.transform.localScale = Vector3.one * cubeSize;
            var r = c.GetComponent<Renderer>();
            if (cubeMaterial != null) r.sharedMaterial = cubeMaterial;
            r.enabled = false;
            renderers[x, y, z] = r;
        }

        Evaluate();
    }

    public Vector3 CellCenter(int x, int y, int z)
    {
        return origin + (new Vector3(x, y, z) + Vector3.one * 0.5f) * cubeSize;
    }

    // ---------- Ex. 1 à 3 : on remplit la grille avec les formes combinées ----------
    public void Evaluate()
    {
        if (Potentials == null) return;
        for (int x = 0; x < count.x; x++)
        for (int y = 0; y < count.y; y++)
        for (int z = 0; z < count.z; z++)
        {
            Potentials[x, y, z] = Combine(CellCenter(x, y, z));
            Refresh(x, y, z);
        }
    }

    // Ex. 3 : opérateurs. Avec des potentiels, ils deviennent max / min :
    //   union        -> max(a, b)  (dans A OU dans B)
    //   intersection -> min(a, b)  (dans A ET dans B)
    //   différence   -> min(a, -b) (dans A et pas dans B)
    float Combine(Vector3 p)
    {
        float v = shapes[0].Potential(p);
        for (int i = 1; i < shapes.Count; i++)
        {
            float s = shapes[i].Potential(p);
            switch (op)
            {
                case CsgOperator.Union:        v = Mathf.Max(v, s);  break;
                case CsgOperator.Intersection: v = Mathf.Min(v, s);  break;
                case CsgOperator.Difference:   v = Mathf.Min(v, -s); break;
            }
        }
        return v;
    }

    void Refresh(int x, int y, int z)
    {
        bool show = Potentials[x, y, z] > threshold;
        if (show != visible[x, y, z])
        {
            visible[x, y, z] = show;
            renderers[x, y, z].enabled = show;
        }
    }

    // ---------- Ex. 6 : ajout / retrait de matière ----------
    /// amount > 0 : ajoute de la matière, amount < 0 : en enlève.
    /// L'effet décroît linéairement du centre de l'outil vers son bord.
    public void Sculpt(Vector3 worldCenter, float toolRadius, float amount)
    {
        if (Potentials == null) return;

        Vector3 local = (worldCenter - origin) / cubeSize;
        int r = Mathf.CeilToInt(toolRadius / cubeSize);
        int cx = Mathf.FloorToInt(local.x), cy = Mathf.FloorToInt(local.y), cz = Mathf.FloorToInt(local.z);

        for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(count.x - 1, cx + r); x++)
        for (int y = Mathf.Max(0, cy - r); y <= Mathf.Min(count.y - 1, cy + r); y++)
        for (int z = Mathf.Max(0, cz - r); z <= Mathf.Min(count.z - 1, cz + r); z++)
        {
            float d = Vector3.Distance(CellCenter(x, y, z), worldCenter);
            if (d > toolRadius) continue;

            float falloff = 1f - d / toolRadius;
            Potentials[x, y, z] = Mathf.Clamp(Potentials[x, y, z] + amount * falloff, -1f, 1f);
            Refresh(x, y, z);
        }
    }
}
