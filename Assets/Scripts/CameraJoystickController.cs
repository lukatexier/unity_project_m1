using UnityEngine;

public class CameraJoystickController : MonoBehaviour
{
    public Joystick cameraJoystick;   // ton joystick camera
    public Transform target;          // la balle
    public float distance = 10f;
    public float height = 4f;
    public float rotationSpeed = 120f;

    private float yaw = 0f;

    void LateUpdate()
    {
        Vector2 input = cameraJoystick.GetClassicDirection();

        // Rotation horizontale
        yaw += input.x * rotationSpeed * Time.deltaTime;

        // Calcul de la rotation
        Quaternion rot = Quaternion.Euler(20f, yaw, 0f);

        // Position de la camera
        Vector3 pos = target.position - rot * Vector3.forward * distance;
        pos.y += height;

        transform.position = pos;
        transform.rotation = rot;
    }
}
