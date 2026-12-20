
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 5;
    public int currentHealth;

    [Header("UI")]
    public TMP_Text healthText;

    [Header("Damage Protection")]
    public float invulnerabilityTime = 0.5f;

    [Header("Damage Sound")]
    public AudioClip damageSound;

    [Range(0f, 1f)]
    public float damageVolume = 0.8f;

    [Header("Damage Screen Effect")]
    public Image damageOverlay;
    [Range(0f, 1f)]
    public float overlayAlpha = 0.4f;
    public float fadeInDuration = 0.08f;
    public float holdDuration = 0.05f;
    public float fadeOutDuration = 0.3f;

    [Header("Death")]
    public float restartDelay = 1f;

    private float nextDamageTime;
    private bool isDead;

    private Coroutine flashCoroutine;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        if (damageOverlay != null)
        {
            Color color = damageOverlay.color;
            color.a = 0f;
            damageOverlay.color = color;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || Time.time < nextDamageTime)
            return;

        if (damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        nextDamageTime =
            Time.time + invulnerabilityTime;

        UpdateHealthUI();
        PlayDamageSound();
        PlayDamageFlash();

        Debug.Log(
            "Игрок получил урон! HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void PlayDamageSound()
    {
        if (damageSound == null)
            return;

        GameObject soundObject =
            new GameObject("Player Damage Sound");

        AudioSource source =
            soundObject.AddComponent<AudioSource>();

        source.clip = damageSound;
        source.volume = damageVolume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;

        source.Play();

        Destroy(soundObject, damageSound.length);
    }

    void PlayDamageFlash()
    {
        if (damageOverlay == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        Color color = damageOverlay.color;

        // Плавное появление
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                0f,
                overlayAlpha,
                Mathf.Clamp01(timer / fadeInDuration)
            );

            damageOverlay.color = color;
            yield return null;
        }

        color.a = overlayAlpha;
        damageOverlay.color = color;

        // Короткая пауза
        yield return new WaitForSecondsRealtime(holdDuration);

        // Плавное исчезновение
        timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                overlayAlpha,
                0f,
                Mathf.Clamp01(timer / fadeOutDuration)
            );

            damageOverlay.color = color;
            yield return null;
        }

        color.a = 0f;
        damageOverlay.color = color;

        flashCoroutine = null;
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text =
                "HP: " + currentHealth + " / " + maxHealth;
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("ИГРОК ПОБЕЖДЁН БОЙКИССЕРАМИ 💔");

        StartCoroutine(RestartScene());
    }

    IEnumerator RestartScene()
    {
        yield return new WaitForSeconds(restartDelay);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
