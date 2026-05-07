using UnityEngine;

public class CameraFreeLook : MonoBehaviour
{
    public Joystick cameraJoystick;
    public float rotationSpeed = 120f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        Vector2 input = cameraJoystick.GetClassicDirection();

        // Rotation horizontale (gauche/droite)
        yaw += input.x * rotationSpeed * Time.deltaTime;

        // Rotation verticale (haut/bas)
        pitch -= input.y * rotationSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -60f, 60f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
