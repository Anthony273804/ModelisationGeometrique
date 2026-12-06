using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class MeshTools
{
    
    // Exercice 2 : centre de gravité (moyenne des sommets) + centrage
    
    public static Vector3 ComputeCentroid(MeshData m)
    {
        double x = 0, y = 0, z = 0;   // double : on additionne 13 000+ petites valeurs
        foreach (Vector3 v in m.vertices) { x += v.x; y += v.y; z += v.z; }
        int n = m.VertexCount;
        return new Vector3((float)(x / n), (float)(y / n), (float)(z / n));
    }

    public static void Center(MeshData m)
    {
        Vector3 c = ComputeCentroid(m);
        for (int i = 0; i < m.VertexCount; i++)
            m.vertices[i] -= c;
    }

    
    // Exercice 3 : normalisation (toutes les coordonnées dans [-1, 1])
   
    public static float Normalize(MeshData m)
    {
        float max = 0f;
        foreach (Vector3 v in m.vertices)
        {
            max = Mathf.Max(max, Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        }
        if (max > 0f)
        {
            for (int i = 0; i < m.VertexCount; i++)
                m.vertices[i] /= max;
        }
        return max;
    }

    
    // Exercice 4 : normales
   

    // Normale de chaque face (non normalisée = longueur proportionnelle à l'aire)
    static Vector3 FaceNormalRaw(MeshData m, int[] f)
    {
        Vector3 a = m.vertices[f[0]];
        Vector3 b = m.vertices[f[1]];
        Vector3 c = m.vertices[f[2]];
        return Vector3.Cross(b - a, c - a);
    }

    // Une normale par face
    public static Vector3[] ComputeFaceNormals(MeshData m)
    {
        Vector3[] normals = new Vector3[m.FaceCount];
        for (int i = 0; i < m.FaceCount; i++)
            normals[i] = FaceNormalRaw(m, m.faces[i]).normalized;
        return normals;
    }

    // Une normale par sommet = moyenne  des normales
    public static Vector3[] ComputeVertexNormals(MeshData m)
    {
        Vector3[] normals = new Vector3[m.VertexCount];
        foreach (int[] f in m.faces)
        {
            Vector3 n = FaceNormalRaw(m, f);
            foreach (int idx in f) normals[idx] += n;
        }
        for (int i = 0; i < normals.Length; i++)
            normals[i] = normals[i].normalized;
        return normals;
    }

    
    // Exercice 5 : suppression de faces + export
    

    // Enlève n faces, puis les sommets qui ne servent plus.
    public static void RemoveRandomFaces(MeshData m, int n, int seed = 0)
    {
        System.Random rng = new System.Random(seed);
        n = Mathf.Min(n, m.FaceCount);
        for (int k = 0; k < n; k++)
            m.faces.RemoveAt(rng.Next(m.FaceCount));
        RemoveUnusedVertices(m);
    }

    // Supprime les sommets non référencés et ré-indexe les faces
    public static void RemoveUnusedVertices(MeshData m)
    {
        int[] newIndex = new int[m.VertexCount];
        for (int i = 0; i < newIndex.Length; i++) newIndex[i] = -1;

        foreach (int[] f in m.faces)
            foreach (int idx in f) newIndex[idx] = 0;      // marque "utilisé"

        List<Vector3> kept = new List<Vector3>();
        for (int i = 0; i < m.VertexCount; i++)
        {
            if (newIndex[i] == 0)
            {
                newIndex[i] = kept.Count;
                kept.Add(m.vertices[i]);
            }
        }
        foreach (int[] f in m.faces)
            for (int k = 0; k < f.Length; k++) f[k] = newIndex[f[k]];

        m.vertices = kept;
    }

    // Écrit un fichier .off (lisible dans MeshLab)
    public static void ExportOff(MeshData m, string path)
    {
        CultureInfo ci = CultureInfo.InvariantCulture;
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("OFF");
        sb.AppendLine(m.VertexCount + " " + m.FaceCount + " 0");
        foreach (Vector3 v in m.vertices)
            sb.AppendLine(v.x.ToString("R", ci) + " " + v.y.ToString("R", ci) + " " + v.z.ToString("R", ci));
        foreach (int[] f in m.faces)
        {
            sb.Append(f.Length);
            foreach (int idx in f) sb.Append(' ').Append(idx);
            sb.AppendLine();
        }
        File.WriteAllText(path, sb.ToString());
    }
}
