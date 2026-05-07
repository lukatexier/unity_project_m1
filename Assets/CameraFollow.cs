using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;

    public float minDistance = 12f;
    public float maxDistance = 22f;

    public float height = 18f;
    public float angle = 55f;

    private Rigidbody rb;

    void Start()
    {
        if (target != null)
            rb = target.GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        float speed = rb != null ? rb.linearVelocity.magnitude : 0f;

        // Dynamic distance based on speed
        float distance = Mathf.Lerp(minDistance, maxDistance, speed / 20f);

        Vector3 offset = new Vector3(0, height, -distance);

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, smooth * Time.deltaTime);

        transform.rotation = Quaternion.Euler(angle, 0, 0);
    }
}
