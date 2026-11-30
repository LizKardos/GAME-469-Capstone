using UnityEngine;

public class CameraPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float pickupDistance = 2f;

    private Rigidbody rb;
    private bool isHeld;
    private Collider[] cameraColliders;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cameraColliders = GetComponentsInChildren<Collider>();
    }

    private void Update()
    {
        if (player == null || holdPoint == null)
            return;

        if (isHeld)
        {
            if (Input.GetKeyDown(KeyCode.Q))
                DropCamera();

            return;
        }

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= pickupDistance && Input.GetKeyDown(KeyCode.E))
        {
            PickUpCamera();
        }
    }

    private void LateUpdate()
    {
        if (!isHeld || holdPoint == null)
            return;

        transform.position = holdPoint.position;
        transform.rotation = holdPoint.rotation;
    }

    private void PickUpCamera()
    {
        isHeld = true;
        IsHeld = true;

        foreach (Collider col in cameraColliders)
        {
            col.enabled = false;
        }

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        transform.SetParent(null);

        transform.position = holdPoint.position;
        transform.rotation = holdPoint.rotation;

        Debug.Log("Camera picked up!");
    }

    private void DropCamera()
    {
        isHeld = false;
        IsHeld = false;

        foreach (Collider col in cameraColliders)
        {
            col.enabled = true;
        }
        transform.SetParent(null, true);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.detectCollisions = true;

            rb.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;

            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.WakeUp();
        }

        Debug.Log("Camera dropped!");
    }
}
