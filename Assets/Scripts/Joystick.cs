using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("References UI")]
    public RectTransform background; // Zone circulaire du joystick 
    public RectTransform handle; // Le petit rond qui se déplace

    // les trois mode du joystick 
    public enum JoystickMode { Classic, Golf, Run }

    [Header("Joystick Mode")]
    public JoystickMode mode = JoystickMode.Classic;

    [Header("Golf Settings")]
    public float maxForce = 10f; // Force maximale renvoyée en mode Golf
    public float golfExponent = 2f; // Exposant pour rendre la force non linéaire

    [Header("Run Settings")]
    public float walkThreshold = 0.4f; // Seuil entre marche et course


    [Header("Resistance Settings")]
    [Range(0.05f, 0.5f)]
    public float lerpResistance = 0.15f; // Vitesse de déplacement du handle

    [Range(0.3f, 1f)]
    public float resistancePower = 0.6f; // Courbe de résistance appliquée à la magnitude


    private Vector2 rawInput;
    private Vector2 resistedInput;
    private Vector2 handlePos;

    // Fonction qui initialise le mouvement du joystick dès que l'utilisateur pose le doigt
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("DOWN");
        OnDrag(eventData);
    }
    // calcule la direction du joystick en fonction du déplacement du doigt
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("DRAG");
        Vector2 pos;

        // Convertit la position écran en position locale dans le joystick
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out pos
        );

        // Normalise la position pour obtenir un cercle de rayon 1
        pos.x /= (background.sizeDelta.x / 2f);
        pos.y /= (background.sizeDelta.y / 2f);

        // Limite la valeur au cercle
        rawInput = pos.magnitude > 1f ? pos.normalized : pos;

        // Applique la résistance
        float distance = rawInput.magnitude;
        float resistedMagnitude = Mathf.Pow(distance, resistancePower);
        resistedInput = rawInput.normalized * resistedMagnitude;

        // Calcule la position cible du handle
        Vector2 targetPos = resistedInput * (background.sizeDelta / 2f);

        handlePos = Vector2.Lerp(handlePos, targetPos, lerpResistance);
        handle.anchoredPosition = handlePos;

       
    }

    // réinitialise le joystick quand l'utilisateur relâche le doigt
    public void OnPointerUp(PointerEventData eventData)
    {
        rawInput = Vector2.zero;
        resistedInput = Vector2.zero;

        handlePos = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    // renvoie la direction du joystick en mode Classic
    public Vector2 GetClassicDirection()
    {
        return resistedInput;
    }

    //  renvoie l'intensité du joystick en mode Run (0 -> 1)
    public float GetRunIntensity()
    {
        return resistedInput.magnitude;
    }

    //indique si l'intensité correspond à la marche
    public bool IsWalking()
    {
        return resistedInput.magnitude < walkThreshold;
    }

    //indique si l'intensité correspond à la course
    public bool IsRunning()
    {
        return resistedInput.magnitude >= walkThreshold;
    }

    //calcule la force du tir en mode Golf
    public float GetGolfForce()
    {
        float distance = resistedInput.magnitude;
        return Mathf.Pow(distance, golfExponent) * maxForce;
    }
}
