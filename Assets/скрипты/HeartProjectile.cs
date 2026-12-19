
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HeartProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float lifetime = 5f;

    [Header("Damage")]
    public int damage = 1;

    private Rigidbody rb;
    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;
    }

    public void Launch(
        Vector3 direction,
        float speed,
        Transform owner)
    {
        Collider[] ownerColliders =
            owner.GetComponentsInChildren<Collider>();

        Collider[] heartColliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider playerCollider in ownerColliders)
        {
            foreach (Collider heartCollider in heartColliders)
            {
                Physics.IgnoreCollision(
                    playerCollider,
                    heartCollider
                );
            }
        }

        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Hit(collision.collider);
    }

    void OnTriggerEnter(Collider other)
    {
        Hit(other);
    }

    void Hit(Collider other)
    {
        if (hasHit) return;

        hasHit = true;

        // Ищем врага на объекте или его родителях
        BoykisserHealth enemy =
            other.GetComponentInParent<BoykisserHealth>();

        if (enemy != null)
        {
            Debug.Log(
     "❤️ Сердечко попало в " + enemy.name +
     ". Урон: " + damage
 );

            enemy.TakeDamage(damage);
        }
        else
        {
            Debug.Log(
                "Сердечко столкнулось с объектом: " +
                other.name + ". Это не враг."
            );
        }

        Destroy(gameObject);
    }
}
