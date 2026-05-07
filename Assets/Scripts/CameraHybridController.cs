using UnityEngine;

public class CameraHybridController : MonoBehaviour
{
    // Modes possibles de la caméra : suivre la balle ou être totalement libre
    public enum CameraMode { FollowBall, FreeLook }
    public CameraMode mode = CameraMode.FollowBall;

    [Header("Follow Settings")]
    public Transform target;      // Objet à suivre
    public float smooth = 5f;     // Vitesse de lissage du mouvement
    public float minDistance = 12f; // Distance minimale derrière la balle
    public float maxDistance = 22f; // Distance maximale selon la vitesse
    public float height = 18f;    // Hauteur de la caméra
    public float angle = 55f;     // Angle fixe de la caméra en mode Follow

    [Header("Free Look Settings")]
    public Joystick cameraJoystick; // Joystick utilisé pour tourner la caméra
    public float rotationSpeed = 120f; // Sensibilité de rotation

    private Rigidbody rb;         // Rigidbody de la balle (pour connaître sa vitesse)
    private float yaw = 0f;       // Rotation horizontale de la caméra
    private float pitch = 20f;    // Rotation verticale de la caméra

    // Initialise les valeurs de rotation et récupère le Rigidbody de la cible
    void Start()
    {
        if (target != null)
            rb = target.GetComponent<Rigidbody>();

        // Récupère la rotation actuelle de la caméra pour initialiser yaw/pitch
        Vector3 rot = transform.eulerAngles;
        yaw = rot.y;
        pitch = rot.x;
    }

    // Appelé après tous les mouvements : choisit quel mode utiliser
    void LateUpdate()
    {
        if (mode == CameraMode.FollowBall)
            FollowBallMode();
        else
            FreeLookMode();
    }

    // ---------------------------------------------------------
    // MODE 1 : CAMERA SUIVANT LA BALLE
    // ---------------------------------------------------------

    // Gère le comportement de la caméra lorsqu'elle suit la balle
    void FollowBallMode()
    {
        if (target == null) return;

        // Récupère la vitesse de la balle (0 si pas de Rigidbody)
        float speed = rb != null ? rb.linearVelocity.magnitude : 0f;

        // Ajuste la distance selon la vitesse (plus la balle va vite, plus la caméra recule)
        float distance = Mathf.Lerp(minDistance, maxDistance, speed / 20f);

        // Calcul du décalage vertical et arrière
        Vector3 offset = new Vector3(0, height, -distance);

        // Position désirée de la caméra
        Vector3 desiredPos = target.position + offset;

        // Déplacement lissé vers la position désirée
        transform.position = Vector3.Lerp(transform.position, desiredPos, smooth * Time.deltaTime);

        // Rotation fixe orientée vers le bas
        transform.rotation = Quaternion.Euler(angle, 0, 0);
    }

    // ---------------------------------------------------------
    // MODE 2 : CAMERA LIBRE (FREE LOOK)
    // ---------------------------------------------------------

    // Gère la rotation libre de la caméra contrôlée par le joystick
    void FreeLookMode()
    {
        // Récupère la direction du joystick
        Vector2 input = cameraJoystick.GetClassicDirection();

        // Rotation horizontale (gauche/droite)
        yaw += input.x * rotationSpeed * Time.deltaTime;

        // Rotation verticale (haut/bas)
        pitch -= input.y * rotationSpeed * Time.deltaTime;

        // Limite l'angle vertical pour éviter de retourner la caméra
        pitch = Mathf.Clamp(pitch, -60f, 60f);

        // Applique la rotation finale
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    // ---------------------------------------------------------
    // SWITCH DE MODE (APPELÉ PAR UN BOUTON UI)
    // ---------------------------------------------------------

    // Active le mode "suivre la balle"
    public void SwitchToFollow()
    {
        mode = CameraMode.FollowBall;
    }

    // Active le mode "caméra libre"
    public void SwitchToFreeLook()
    {
        mode = CameraMode.FreeLook;
    }
}
