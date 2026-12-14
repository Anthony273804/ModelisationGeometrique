using UnityEngine;

/// Ex. 6 : outil de sculpture.
/// À mettre sur une sphère Unity (sans collider). Son rayon = rayon d'action de l'outil.
///   Clic gauche  : ajoute de la matière
///   Clic droit   : enlève de la matière
///   Molette      : éloigne / rapproche l'outil de la caméra
/// (Si tu utilises le nouveau Input System : Project Settings > Player > Active Input Handling = "Both".)
public class SculptTool : MonoBehaviour
{
    public VoxelGrid grid;
    public Camera cam;
    public float strength = 2f;      // potentiel ajouté par seconde
    public float depth = 8f;         // distance de l'outil à la caméra
    public float scrollSpeed = 2f;

    void Start()
    {
        if (cam == null) cam = Camera.main;

        // Les potentiels sont maintenant modifiés à la main :
        // on arrête de les recalculer depuis les formes à chaque frame.
        grid.liveUpdate = false;
    }

    void Update()
    {
        // L'outil suit la souris
        depth = Mathf.Max(1f, depth + Input.mouseScrollDelta.y * scrollSpeed * 0.5f);
        Vector3 mouse = Input.mousePosition;
        mouse.z = depth;
        transform.position = cam.ScreenToWorldPoint(mouse);

        float radius = transform.lossyScale.x * 0.5f;   // sphère Unity : diamètre = échelle

        if (Input.GetMouseButton(0))
            grid.Sculpt(transform.position, radius, +strength * Time.deltaTime);
        if (Input.GetMouseButton(1))
            grid.Sculpt(transform.position, radius, -strength * Time.deltaTime);
    }
}
