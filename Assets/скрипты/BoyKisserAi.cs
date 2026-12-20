
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class BoykisserAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Rotation")]
    public Vector3 rotationOffset;
    public float rotationSpeed = 10f;

    [Header("Detection")]
    public float detectionRadius = 12f;
    public float loseRadius = 18f;

    [Header("Movement")]
    public float wanderSpeed = 2f;
    public float chaseSpeed = 4f;
    public float wanderRadius = 8f;
    public float wanderWaitTime = 3f;

    private Rigidbody rb;
    private NavMeshAgent agent;

    private Vector3 targetPosition;
    private float wanderTimer;
    private float fixedY;
    private bool chasing;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();

        // NavMesh управляет маршрутом и перемещением.
        // Rigidbody остаётся для движущегося Collider.
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = wanderSpeed;
        agent.acceleration = 12f;
        agent.angularSpeed = 360f;
        agent.autoBraking = true;
        agent.stoppingDistance = 1.5f;
        agent.baseOffset = 0f;
    }

    void Start()
    {
        fixedY = transform.position.y;

        if (agent.isOnNavMesh)
            agent.nextPosition = transform.position;

        IgnorePlayerCollision();
        PickNewWanderPoint();
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (!chasing && distance <= detectionRadius)
            chasing = true;

        if (chasing && distance > loseRadius)
            chasing = false;

        if (chasing)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            Wander();
        }

        RotateTowardsMovement();
    }

    void LateUpdate()
    {
        if (!agent.isOnNavMesh)
            return;

        // Синхронизируем NavMesh и физическое тело.
        Vector3 position = agent.nextPosition;
        position.y = fixedY;

        transform.position = position;
        rb.position = position;
        agent.nextPosition = position;
    }

    void Wander()
    {
        agent.speed = wanderSpeed;
        wanderTimer -= Time.deltaTime;

        if (!agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance < 0.7f ||
             wanderTimer <= 0f))
        {
            PickNewWanderPoint();
        }

        agent.SetDestination(targetPosition);
    }

    void PickNewWanderPoint()
    {
        Vector2 random =
            Random.insideUnitCircle * wanderRadius;

        Vector3 randomPoint = transform.position +
            new Vector3(random.x, 0f, random.y);

        if (NavMesh.SamplePosition(
            randomPoint,
            out NavMeshHit hit,
            wanderRadius,
            NavMesh.AllAreas))
        {
            targetPosition = hit.position;
        }
        else
        {
            targetPosition = transform.position;
        }

        wanderTimer = wanderWaitTime;
    }

    void RotateTowardsMovement()
    {
        Vector3 direction = agent.desiredVelocity;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction.normalized) *
            Quaternion.Euler(rotationOffset);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void IgnorePlayerCollision()
    {
        if (player == null)
            return;

        CharacterController playerController =
            player.GetComponent<CharacterController>();

        if (playerController == null)
            playerController =
                player.GetComponentInChildren<CharacterController>();

        if (playerController == null)
            playerController =
                player.GetComponentInParent<CharacterController>();

        if (playerController == null)
            return;

        Collider[] enemyColliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider enemyCollider in enemyColliders)
        {
            if (enemyCollider == null || enemyCollider.isTrigger)
                continue;

            Physics.IgnoreCollision(
                enemyCollider,
                playerController,
                true
            );
        }
    }
}
