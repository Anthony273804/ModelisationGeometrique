using UnityEngine;

/// Une forme = une fonction de potentiel. Potentiel > 0 : intérieur, 0 : surface, < 0 : extérieur.
public abstract class ImplicitShape : MonoBehaviour
{
    public abstract float Potential(Vector3 worldPoint);
    public abstract Bounds WorldBounds();
}
