using UnityEngine;

/// Ex. 1 : sphère. Rayon = rayon * plus grande échelle du Transform.
public class SphereShape : ImplicitShape
{
    public float radius = 1f;

    float WorldRadius
    {
        get
        {
            Vector3 s = transform.lossyScale;
            return radius * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
        }
    }

    public override float Potential(Vector3 p)
    {
        return 1f - Vector3.Distance(p, transform.position) / WorldRadius;
    }

    public override Bounds WorldBounds()
    {
        return new Bounds(transform.position, Vector3.one * 2f * WorldRadius);
    }
}
