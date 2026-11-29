using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public class SecurityAIController: MonoBehaviour
{
    public enum AIState
    {
        Idle,
        Patrol,
        Detect,
        Chase,
        Search
    }

    [Header("Current State")]
    public AIState currentState = AIState.Patrol;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float stoppingDistance = 1.5f;

    [Header("Player Detection")]
    public float detectionRange = 8f;
    public float loseRange = 15f;
    public LayerMask playerLayer;

    [Header("Patrol Points")]
    public Transform[] patrolPoints;

    [Header("Search Settings")]
    public float searchDuration = 5f;

    [Header("Detection Sound")]
    public AudioSource audioSource;
    public AudioClip detectionSound;

    private int currentPatrolIndex = 0;
    private float searchTimer;

    private NavMeshAgent agent;
    private Transform targetPlayer;
    private Vector3 lastKnownPosition;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent is missing!");
            enabled = false;
            return;
        }

        agent.speed = patrolSpeed;
        agent.stoppingDistance = stoppingDistance;
    }

    void Update()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

        switch (currentState)
        {
            case AIState.Idle:
                Idle();
                break;

            case AIState.Patrol:
                Patrol();
                break;

            case AIState.Detect:
                Detect();
                break;

            case AIState.Chase:
                Chase();
                break;

            case AIState.Search:
                Search();
                break;
        }
    }

    void Idle()
    {
        agent.isStopped = true;

        Transform player = FindPlayer();

        if (player != null)
        {
            targetPlayer = player;
            currentState = AIState.Detect;
        }
    }

    void Patrol()
    {
        Transform player = FindPlayer();

        if (player != null)
        {
            targetPlayer = player;
            currentState = AIState.Detect;
            return;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        Transform destination = patrolPoints[currentPatrolIndex];

        if (destination == null)
            return;

        agent.isStopped = false;
        agent.speed = patrolSpeed;
        agent.SetDestination(destination.position);

        if (!agent.pathPending &&
            agent.remainingDistance <= stoppingDistance)
        {
            currentPatrolIndex++;

            if (currentPatrolIndex >= patrolPoints.Length)
            {
                currentPatrolIndex = 0;
            }
        }
    }

    void Detect()
    {
        if (targetPlayer == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        lastKnownPosition = targetPlayer.position;

        if (audioSource != null && detectionSound != null)
        {
            audioSource.PlayOneShot(detectionSound);
        }

        currentState = AIState.Chase;
    }

    void Chase()
    {
        if (targetPlayer == null)
        {
            StartSearching();
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            targetPlayer.position
        );

        if (distance > loseRange)
        {
            StartSearching();
            return;
        }

        lastKnownPosition = targetPlayer.position;

        agent.isStopped = false;
        agent.speed = chaseSpeed;

        agent.SetDestination(lastKnownPosition);
    }

    void Search()
    {
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        agent.SetDestination(lastKnownPosition);

        searchTimer -= Time.deltaTime;

        bool reachedPosition =
            !agent.pathPending &&
            agent.remainingDistance <= stoppingDistance;

        if (reachedPosition || searchTimer <= 0f)
        {
            targetPlayer = null;
            currentState = AIState.Patrol;
        }
    }

    void StartSearching()
    {
        targetPlayer = null;
        searchTimer = searchDuration;
        currentState = AIState.Search;
    }

    Transform FindPlayer()
    {
        Collider[] nearbyPlayers = Physics.OverlapSphere(
            transform.position,
            detectionRange,
            playerLayer
        );

        Transform closestPlayer = null;
        float closestDistance = detectionRange;

        foreach (Collider player in nearbyPlayers)
        {
            float distance = Vector3.Distance(
                transform.position,
                player.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = player.transform;
            }
        }

        return closestPlayer;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}