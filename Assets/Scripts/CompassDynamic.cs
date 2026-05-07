using UnityEngine;
using UnityEngine.UI;

public class CompassDynamic : MonoBehaviour
{
    public RectTransform content;          // Bande horizontale contenant toutes les graduations
    public Transform cameraTransform;      // Transform de la caméra utilisée pour connaître l'orientation

    public GameObject tickPrefab;          // Prefab d'une graduation simple (petit trait)
    public GameObject labelPrefab;         // Prefab d'un label (N, E, S, O)

    public GameObject targetPrefab;        // Prefab de l'indicateur de cible (optionnel)
    public Transform ball;                 // Objet suivi par la cible (ex: balle)

    public float spacing = 10f;            // Espacement horizontal entre chaque graduation

    private RectTransform targetRT;        // Référence UI de la cible instanciée

    // Initialise la boussole : génère les graduations et instancie la cible si nécessaire
    void Start()
    {
        GenerateCompass();

        // Instancie l'indicateur de cible si un prefab est fourni
        if (targetPrefab != null)
        {
            GameObject t = Instantiate(targetPrefab, content);
            targetRT = t.GetComponent<RectTransform>();
        }
    }

    // Met à jour la position de la boussole et de la cible en fonction de la rotation de la caméra
    void Update()
    {
        // Angle horizontal de la caméra (0 à 360)
        float angle = cameraTransform.eulerAngles.y;

        // Convertit l'angle en déplacement horizontal de la bande
        float pos = -angle * spacing;

        // Largeur totale de la bande (720 degrés pour boucler deux fois)
        float loopWidth = 720f * spacing;

        // Gestion du wrap pour éviter un trou visuel
        if (pos < -loopWidth)
            pos += loopWidth;
        else if (pos > 0)
            pos -= loopWidth;

        // Applique le déplacement
        content.anchoredPosition = new Vector2(pos, 0);

        // Met à jour la position de la cible
        UpdateTarget();
    }

    // Génère toutes les graduations et labels de la boussole
    void GenerateCompass()
    {
        for (int i = 0; i < 720; i += 10)
        {
            // --- Graduation simple ---
            GameObject tick = Instantiate(tickPrefab, content);
            RectTransform rt = tick.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(i * spacing, 0);

            // --- Labels des points cardinaux ---
            if (i % 90 == 0)
            {
                GameObject label = Instantiate(labelPrefab, content);
                RectTransform lrt = label.GetComponent<RectTransform>();
                lrt.anchoredPosition = new Vector2(i * spacing, -10);

                Text txt = label.GetComponent<Text>();

                int angle = i % 360;

                if (angle == 0) txt.text = "N";
                if (angle == 90) txt.text = "E";
                if (angle == 180) txt.text = "S";
                if (angle == 270) txt.text = "O";
            }
        }

        // Ajuste la largeur totale de la bande
        content.sizeDelta = new Vector2(720 * spacing, content.sizeDelta.y);
    }

    // Met à jour la position de la cible en fonction de la direction de la balle
    void UpdateTarget()
    {
        if (ball == null || targetRT == null) return;

        // Direction de la balle par rapport à la caméra
        Vector3 dir = ball.position - cameraTransform.position;

        // Convertit la direction en angle (0 à 360)
        float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        // Convertit l'angle en position horizontale
        float x = angle * spacing;

        // Positionne la cible sur la boussole
        targetRT.anchoredPosition = new Vector2(x, 0);
    }
}
