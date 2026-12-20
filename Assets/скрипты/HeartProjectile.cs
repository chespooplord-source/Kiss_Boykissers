
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HeartProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float lifetime = 5f;

    [Header("Damage")]
    public int damage = 1;

    [Header("Hit Sound")]
    public AudioClip hitSound;
    [Range(0f, 1f)]
    public float hitVolume = 0.8f;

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

        BoykisserHealth enemy =
            other.GetComponentInParent<BoykisserHealth>();

        if (enemy != null)
        {
            Debug.Log("❤️ Сердечко попало в бойкиссера!");

            enemy.TakeDamage(damage);

            // Создаём отдельный звук, который не исчезнет
            // вместе с сердечком
            if (hitSound != null)
            {
                GameObject soundObject = new GameObject("Hit Sound");

                AudioSource source = soundObject.AddComponent<AudioSource>();

                source.clip = hitSound;
                source.volume = hitVolume;
                source.spatialBlend = 0f;
                source.playOnAwake = false;

                source.Play();

                Destroy(soundObject, hitSound.length);
            }
        }

        Destroy(gameObject);
    }
}
