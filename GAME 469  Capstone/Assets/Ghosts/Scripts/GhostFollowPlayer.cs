using UnityEngine;
using UnityEngine.AI;

public class GhostFollowPlayer : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Chase Settings")]
    [SerializeField] private float ghostSpeed = 3.5f;
    [SerializeField] private float updateRate = 0.2f;

    [Header("Stun Settings")]
    [SerializeField] private float stunDuration = 3f;

    [Header("Game Over")]
    [SerializeField] private float catchDistance = 1.5f;
    [SerializeField] private GameOverManager gameOverManager;

    private bool isStunned = false;
    public bool IsStunned => isStunned;
    private float stunTimer = 0f;
    private NavMeshAgent agent;
    private float timer;
    private Renderer[] ghostRenderers;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = ghostSpeed;

        ghostRenderers = GetComponentsInChildren<Renderer>();
    }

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
        if (player == null)
        {
            return;
        }

        if (!agent.isOnNavMesh)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);


        if (isStunned)
        {
            stunTimer -= Time.deltaTime;

            if (stunTimer <= 0f)
            {
                isStunned = false;
                agent.isStopped = false;

                foreach (Renderer ghostRenderer in ghostRenderers)
                {
                    ghostRenderer.enabled = true;
                }

                Debug.Log("Ghost reappeared!");
            }

            return;
        }

        if (distanceToPlayer <= catchDistance)
        {
            gameOverManager.ShowGameOver();
            return;
        }

        timer += Time.deltaTime;

        if (timer >= updateRate)
        {
            agent.SetDestination(player.position);
            timer = 0f;
        }
    }

    public void StunGhost()
    {
        isStunned = true;
        stunTimer = stunDuration;

        agent.isStopped = true;

        foreach (Renderer ghostRenderer in ghostRenderers)
        {
            ghostRenderer.enabled = false;
        }

        Debug.Log("Ghost has been stunned!");
    }
}
