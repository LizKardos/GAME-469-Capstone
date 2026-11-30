using UnityEngine;

public class FilmCanisterPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private float pickupDistance = 2f;
    [SerializeField] private Transform player;

    [Header("Camera")]
    [SerializeField] private InGameCamera cameraScript;

    private bool collected = false;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (collected || player == null || cameraScript == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= pickupDistance &&
            Input.GetKeyDown(KeyCode.E))
        {
            collected = true;

            cameraScript.RefillShots();

            Destroy(gameObject);
        }
    }
}
