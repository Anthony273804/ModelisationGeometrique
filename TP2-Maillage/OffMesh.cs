using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// ---------------------------------------------------------------
// 1) Structure de données : le contenu brut du fichier OFF
// ---------------------------------------------------------------
public class MeshData
{
    public List<Vector3> vertices = new List<Vector3>();
    public List<int[]> faces = new List<int[]>();   // chaque face = indices de sommets
    public int edgeCount;                           // lu dans l'en-tête (souvent 0)

    public int VertexCount { get { return vertices.Count; } }
    public int FaceCount { get { return faces.Count; } }
}

// ---------------------------------------------------------------
// 2) Lecture / chargement du format OFF
// ---------------------------------------------------------------
public static class OffLoader
{
    public static MeshData Load(string path)
    {
        MeshData data = new MeshData();
        CultureInfo ci = CultureInfo.InvariantCulture; // '.' comme séparateur décimal

        using (StreamReader reader = new StreamReader(path))
        {
            // Ligne "OFF"
            string line = NextLine(reader);
            if (line == null || !line.StartsWith("OFF"))
                throw new Exception("Fichier OFF invalide : en-tête 'OFF' manquant.");

            // Ligne "nbSommets nbFaces nbAretes"
            string[] header = NextLine(reader).Split(new[] { ' ', '\t' },
                                StringSplitOptions.RemoveEmptyEntries);
            int nbVertices = int.Parse(header[0]);
            int nbFaces = int.Parse(header[1]);
            data.edgeCount = header.Length > 2 ? int.Parse(header[2]) : 0;

            // Sommets : "x y z"
            for (int i = 0; i < nbVertices; i++)
            {
                string[] t = NextLine(reader).Split(new[] { ' ', '\t' },
                                StringSplitOptions.RemoveEmptyEntries);
                data.vertices.Add(new Vector3(
                    float.Parse(t[0], ci),
                    float.Parse(t[1], ci),
                    float.Parse(t[2], ci)));
            }

            // Faces : "n i1 i2 ... in"
            for (int f = 0; f < nbFaces; f++)
            {
                string[] t = NextLine(reader).Split(new[] { ' ', '\t' },
                                StringSplitOptions.RemoveEmptyEntries);
                int n = int.Parse(t[0]);
                int[] indices = new int[n];
                for (int k = 0; k < n; k++)
                    indices[k] = int.Parse(t[k + 1]);
                data.faces.Add(indices);
            }
        }
        return data;
    }

    // Ignore les lignes vides et les commentaires (#)
    static string NextLine(StreamReader r)
    {
        string l;
        while ((l = r.ReadLine()) != null)
        {
            l = l.Trim();
            if (l.Length > 0 && !l.StartsWith("#")) return l;
        }
        return null;
    }
}

// ---------------------------------------------------------------
// 3) Composant Unity : charge, traite, exporte et affiche
// ---------------------------------------------------------------
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class OffMesh : MonoBehaviour
{
    [Header("Chargement")]
    [Tooltip("Chemin relatif à Assets/StreamingAssets")]
    public string fileName = "monmaillage.off";

    [Header("Traitements (exercices 2 et 3)")]
    public bool centerMesh = true;
    public bool normalizeMesh = true;
    public float displayScale = 1f;     // après normalisation : coordonnées dans [-1, 1]

    [Header("Normales (exercice 4)")]
    public bool useComputedNormals = true;   // décocher pour comparer l'éclairage
    [Tooltip("OFF est en général anti-horaire ; Unity attend le sens horaire")]
    public bool flipWinding = true;

    [Header("Export (exercice 5)")]
    public bool exportAfterRemoval = false;
    public int facesToRemove = 1000;
    public string exportFileName = "maillage_reduit.off";

    public MeshData data;

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        data = OffLoader.Load(path);
        Debug.Log("Chargé : " + data.VertexCount + " sommets, " + data.FaceCount + " faces");

        if (centerMesh)
        {
            Debug.Log("Centre de gravité avant : " + MeshTools.ComputeCentroid(data).ToString("F5"));
            MeshTools.Center(data);
            Debug.Log("Centre de gravité après : " + MeshTools.ComputeCentroid(data).ToString("F5"));
        }
        if (normalizeMesh)
        {
            float max = MeshTools.Normalize(data);
            Debug.Log("Normalisation : division par " + max);
        }

        // Export d'un maillage amputé de n faces
        if (exportAfterRemoval)
        {
            MeshData copy = OffLoader.Load(path);
            if (centerMesh) MeshTools.Center(copy);
            if (normalizeMesh) MeshTools.Normalize(copy);
            MeshTools.RemoveRandomFaces(copy, facesToRemove);
            string outPath = Path.Combine(Application.dataPath, exportFileName);
            MeshTools.ExportOff(copy, outPath);
            Debug.Log("Export : " + copy.VertexCount + " sommets, " + copy.FaceCount + " faces -> " + outPath);
        }

        BuildUnityMesh();
    }

    void BuildUnityMesh()
    {
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        Vector3[] verts = new Vector3[data.VertexCount];
        for (int i = 0; i < verts.Length; i++) verts[i] = data.vertices[i] * displayScale;
        mesh.vertices = verts;

        List<int> tris = new List<int>();
        foreach (int[] f in data.faces)
        {
            for (int k = 1; k < f.Length - 1; k++)   // triangulation en éventail
            {
                tris.Add(f[0]);
                tris.Add(flipWinding ? f[k + 1] : f[k]);
                tris.Add(flipWinding ? f[k] : f[k + 1]);
            }
        }
        mesh.triangles = tris.ToArray();

        if (useComputedNormals)
            mesh.normals = MeshTools.ComputeVertexNormals(data);   // nos normales
        // sinon : pas de normales -> éclairage incorrect (pour comparer)

        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
    }
}