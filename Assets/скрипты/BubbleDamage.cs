
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(ParticleSystem))]
public class BubbleDamage : MonoBehaviour
{
    [Header("Damage")]
    public int damagePerBubble = 1;

    [Header("Damage Sound")]
    public AudioClip damageSound;

    [Range(0f, 1f)]
    public float damageVolume = 0.8f;

    private ParticleSystem particles;

    private List<ParticleCollisionEvent> collisionEvents =
        new List<ParticleCollisionEvent>();

    private Dictionary<BoykisserHealth, float> soundCooldowns =
        new Dictionary<BoykisserHealth, float>();

    void Awake()
    {
        particles = GetComponent<ParticleSystem>();
    }

    void OnParticleCollision(GameObject other)
    {
        BoykisserHealth enemy =
            other.GetComponentInParent<BoykisserHealth>();

        if (enemy == null)
            return;

        int collisionCount = particles.GetCollisionEvents(
            other,
            collisionEvents
        );

        if (collisionCount <= 0)
            return;

        // Каждое столкновение отдельного пузырька наносит урон
        for (int i = 0; i < collisionCount; i++)
        {
            enemy.TakeDamage(damagePerBubble);
        }

        // Звук попадания не должен играть семь раз одновременно
        if (!soundCooldowns.ContainsKey(enemy) ||
            Time.time >= soundCooldowns[enemy])
        {
            PlayDamageSound();
            soundCooldowns[enemy] = Time.time + 0.15f;
        }
    }

    void PlayDamageSound()
    {
        if (damageSound == null)
            return;

        GameObject soundObject =
            new GameObject("Bubble Damage Sound");

        AudioSource source =
            soundObject.AddComponent<AudioSource>();

        source.clip = damageSound;
        source.volume = damageVolume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;

        source.Play();

        Destroy(soundObject, damageSound.length);
    }
}
