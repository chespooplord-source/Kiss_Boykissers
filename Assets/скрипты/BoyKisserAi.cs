
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoykisserAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Visual")]
    public Transform visual;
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

    [Header("Physics")]
    public float pushDistance = 1.3f;
    public float pushSpeed = 2.5f;

    private Rigidbody rb;
    private CharacterController playerController;

    private Vector3 targetPosition;
    private float wanderTimer;
    private bool chasing;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.mass = 5f;

        rb.constraints =
            RigidbodyConstraints.FreezeRotation;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;
    }

    void Start()
    {
        PickNewWanderPoint();
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            StopHorizontalMovement();
            return;
        }

        if (playerController == null)
            playerController =
                player.GetComponent<CharacterController>();

        float distance = Vector3.Distance(
            rb.position,
            player.position
        );

        if (!chasing && distance <= detectionRadius)
            chasing = true;

        if (chasing && distance > loseRadius)
            chasing = false;

        if (chasing)
        {
            MoveTowards(player.position, chaseSpeed);
        }
        else
        {
            Wander();
        }

        PushPlayer();
    }

    void Wander()
    {
        wanderTimer -= Time.fixedDeltaTime;

        if (Vector3.Distance(rb.position, targetPosition) < 0.7f ||
            wanderTimer <= 0f)
        {
            PickNewWanderPoint();
        }

        MoveTowards(targetPosition, wanderSpeed);
    }

    void PickNewWanderPoint()
    {
        Vector2 random =
            Random.insideUnitCircle * wanderRadius;

        targetPosition = new Vector3(
            rb.position.x + random.x,
            rb.position.y,
            rb.position.z + random.y
        );

        wanderTimer = wanderWaitTime;
    }


    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 direction = target - rb.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.04f)
        {
            StopHorizontalMovement();
            return;
        }

        direction.Normalize();

        // Движение с сохранением гравитации
        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );

        // Поворачиваем ВСЁ тело бойкиссера
        Quaternion targetRotation =
            Quaternion.LookRotation(direction) *
            Quaternion.Euler(rotationOffset);

        rb.MoveRotation(
            Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                rotationSpeed * 100f * Time.fixedDeltaTime
            )
        );
    }


    void StopHorizontalMovement()
    {
        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );
    }

    void PushPlayer()
    {
        if (playerController == null)
            return;

        Vector3 direction = player.position - rb.position;
        direction.y = 0f;

        if (direction.magnitude > pushDistance)
            return;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        playerController.Move(
            direction * pushSpeed * Time.fixedDeltaTime
        );
    }
}
