using UnityEngine;
using UnityEngine.UI;

public class GhostFearMeter : MonoBehaviour
{
    [Header("Fear Settings")]
    [SerializeField] private float maximumFearDistance = 15f;
    [SerializeField] private float increaseSpeed = 1.5f;
    [SerializeField] private float decreaseSpeed = 0.5f;
    [SerializeField] private float fullFearDistance = 3f;

    [Header("UI")]
    [SerializeField] private Image fearMeterFill;

    [Header("Screen Shake")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float shakeIntensity = 0.08f;
    [SerializeField] private float shakeSpeed = 20f;
    [SerializeField] private float fearThreshold = 0.75f;

    private Vector3 originalCameraPosition;
    private float currentFear = 0f;
    private bool ghostNearby = false;

    private void Start()
    {
        if (playerCamera != null)
        {
            originalCameraPosition = playerCamera.localPosition;
        }
    }

    private void Update()
    {
        GameObject[] ghosts = GameObject.FindGameObjectsWithTag("Ghost");

        float closestDistance = Mathf.Infinity;

        ghostNearby = false;

        foreach (GameObject ghost in ghosts)
        {
            GhostFollowPlayer ghostAI = ghost.GetComponent<GhostFollowPlayer>();

            if (ghostAI != null && ghostAI.IsStunned) continue;

            float distance = Vector3.Distance(transform.position,ghost.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                ghostNearby = true;
            }
        }

        float targetFear = Mathf.InverseLerp(maximumFearDistance,fullFearDistance,closestDistance);

        float speed = targetFear > currentFear ? increaseSpeed : decreaseSpeed;

        currentFear = Mathf.MoveTowards(currentFear, targetFear,speed * Time.deltaTime);

        if (fearMeterFill != null)
        {
            fearMeterFill.fillAmount = currentFear;
        }

        UpdateCameraShake();
    }

    private void UpdateCameraShake()
    {
        if (playerCamera == null)
            return;

        if (ghostNearby && currentFear >= fearThreshold)
        {
            float shakeX =
                (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f;

            float shakeY =
                (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f;

            Vector3 shakeOffset = new Vector3(shakeX * shakeIntensity,shakeY * shakeIntensity,0f);

            playerCamera.localPosition = originalCameraPosition + shakeOffset;
        }
        else
        {
            playerCamera.localPosition = originalCameraPosition;
        }
    }
}
