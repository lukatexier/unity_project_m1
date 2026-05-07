using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("References")]
    public Joystick joystick;
    public Rigidbody rb;

    [Header("Classic / Run Settings")]
    public float classicAcceleration = 1.5f;
    public float walkAcceleration = 1f;
    public float runAcceleration = 2.5f;

    [Header("Golf Settings")]
    public float golfFriction = 0.995f;     // friction au sol
    public float golfMinSpeed = 0.01f;      // seuil d arret
    public float verticalMultiplier = 6f;   // hauteur du lift
    public float gravityMultiplier = 1.4f;  // gravite plus forte

    [Header("Ground Detection")]
    public LayerMask groundMask;
    public float groundCheckDistance = 0.25f;

    private bool isCharging = false;
    private float storedForce = 0f;

    private Vector2 lastDir = Vector2.up;

    void Start()
    {
        // Augmente la gravite globale
        Physics.gravity = new Vector3(0, -9.81f * gravityMultiplier, 0);
    }

    void FixedUpdate()
    {
        switch (joystick.mode)
        {
            case Joystick.JoystickMode.Classic:
                MoveClassic();
                break;

            case Joystick.JoystickMode.Golf:
                ChargeGolf();
                ApplyGolfFriction();
                break;

            case Joystick.JoystickMode.Run:
                MoveRun();
                break;
        }
    }

    // ---------------------------------------------------------
    // GROUND CHECK
    // ---------------------------------------------------------
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
    }

    // ---------------------------------------------------------
    // CLASSIC MODE
    // ---------------------------------------------------------
    void MoveClassic()
    {
        Vector2 dir = joystick.GetClassicDirection();
        Vector3 move = new Vector3(dir.x, 0, dir.y);

        Vector3 v = rb.linearVelocity;
        v.x *= 0.75f;
        v.z *= 0.75f;
        rb.linearVelocity = v;

        rb.AddForce(move * classicAcceleration * 3f, ForceMode.VelocityChange);

        float maxSpeed = 8f;
        Vector3 vel = rb.linearVelocity;
        vel = Vector3.ClampMagnitude(vel, maxSpeed);
        rb.linearVelocity = vel;
    }

    // ---------------------------------------------------------
    // GOLF MODE (pull-back + lift + friction sol)
    // ---------------------------------------------------------
    void ChargeGolf()
    {
        float force = joystick.GetGolfForce();
        Vector2 dir = joystick.GetClassicDirection();

        if (dir.magnitude > 0.05f)
            lastDir = dir;

        if (force > 0f)
        {
            isCharging = true;
            storedForce = force;
        }

        if (isCharging && force < 0.01f)
        {
            rb.linearVelocity = Vector3.zero;

            Vector3 shootDir = new Vector3(-lastDir.x, 0, -lastDir.y).normalized;

            // Force horizontale
            rb.AddForce(shootDir * storedForce * 20f, ForceMode.Impulse);

            // Lift vertical
            rb.AddForce(Vector3.up * storedForce * verticalMultiplier, ForceMode.Impulse);

            isCharging = false;
            storedForce = 0f;
        }
    }

    void ApplyGolfFriction()
    {
        // Pas de friction en l air
        if (!IsGrounded())
            return;

        Vector3 v = rb.linearVelocity;

        v.x *= golfFriction;
        v.z *= golfFriction;

        if (v.magnitude < golfMinSpeed)
            v = Vector3.zero;

        rb.linearVelocity = v;

        if (rb.angularVelocity.magnitude < 0.05f)
            rb.angularVelocity = Vector3.zero;
    }

    // ---------------------------------------------------------
    // RUN MODE
    // ---------------------------------------------------------
    void MoveRun()
    {
        Vector2 dir = joystick.GetClassicDirection();
        Vector3 move = new Vector3(dir.x, 0, dir.y);

        float acceleration = joystick.IsWalking() ? walkAcceleration : runAcceleration;

        Vector3 v = rb.linearVelocity;
        v.x *= 0.75f;
        v.z *= 0.75f;
        rb.linearVelocity = v;

        rb.AddForce(move * acceleration * 3f, ForceMode.VelocityChange);

        float maxSpeed = 10f;
        Vector3 vel = rb.linearVelocity;
        vel = Vector3.ClampMagnitude(vel, maxSpeed);
        rb.linearVelocity = vel;
    }
}
