
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.AI;
using System.Collections;

public class BoykisserHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [Min(1)]
    public int maxHealth = 5;

    [Header("Death Sound")]
    public AudioClip deathSound;

    [Range(0f, 1f)]
    public float deathVolume = 0.8f;

    [Header("Death Dissolve")]
    public float dissolveDuration = 0.8f;

    [Header("Damage Material")]
    public Material damageMaterial;

    public float fadeToDamage = 0.12f;
    public float damageHoldTime = 0.08f;
    public float fadeBack = 0.3f;

    private int currentHealth;
    private bool isDead = false;

    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private Material[][] runtimeMaterials;

    private Coroutine damageCoroutine;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        originalMaterials = new Material[renderers.Length][];
        runtimeMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;

            runtimeMaterials[i] =
                new Material[originalMaterials[i].Length];

            for (int j = 0; j < originalMaterials[i].Length; j++)
            {
                Material original = originalMaterials[i][j];

                if (original == null)
                    continue;

                Material runtime = new Material(original);

                SetupTransparentMaterial(runtime);

                runtimeMaterials[i][j] = runtime;
            }

            renderers[i].materials = runtimeMaterials[i];
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    void SetupTransparentMaterial(Material material)
    {
        if (material.HasProperty("_Surface"))
            material.SetFloat("_Surface", 1f);

        if (material.HasProperty("_Blend"))
            material.SetFloat("_Blend", 0f);

        if (material.HasProperty("_SrcBlend"))
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);

        if (material.HasProperty("_DstBlend"))
            material.SetFloat(
                "_DstBlend",
                (float)BlendMode.OneMinusSrcAlpha
            );

        if (material.HasProperty("_ZWrite"))
            material.SetFloat("_ZWrite", 0f);

        material.SetOverrideTag("RenderType", "Transparent");

        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;

        Debug.Log(
            gameObject.name + " получил любовь! HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth > 0)
        {
            PlayDamageEffect();
        }
        else
        {
            Die();
        }
    }

    void PlayDamageEffect()
    {
        if (damageMaterial == null)
            return;

        if (damageCoroutine != null)
            StopCoroutine(damageCoroutine);

        damageCoroutine = StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        float timer = 0f;

        while (timer < fadeToDamage)
        {
            timer += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                timer / fadeToDamage
            );

            BlendMaterials(t, false);

            yield return null;
        }

        BlendMaterials(1f, false);

        yield return new WaitForSeconds(damageHoldTime);

        timer = 0f;

        while (timer < fadeBack)
        {
            timer += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                timer / fadeBack
            );

            BlendMaterials(t, true);

            yield return null;
        }

        BlendMaterials(1f, true);

        damageCoroutine = null;
    }

    void BlendMaterials(float t, bool returning)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            for (int j = 0; j < runtimeMaterials[i].Length; j++)
            {
                Material original = originalMaterials[i][j];
                Material runtime = runtimeMaterials[i][j];

                if (original == null || runtime == null)
                    continue;

                if (!returning)
                {
                    runtime.Lerp(
                        original,
                        damageMaterial,
                        t
                    );
                }
                else
                {
                    runtime.Lerp(
                        damageMaterial,
                        original,
                        t
                    );
                }
            }
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("БОЙКИССЕР ПОБЕЖДЁН ЛЮБОВЬЮ ❤️");

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        // Отключаем коллайдеры, чтобы враг больше не атаковал
        // и не взаимодействовал с игроком во время исчезновения.
        Collider[] colliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        // Останавливаем навигацию врага.
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null && agent.enabled)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (deathSound != null)
        {
            GameObject soundObject =
                new GameObject("Boykisser Death Sound");

            AudioSource source =
                soundObject.AddComponent<AudioSource>();

            source.clip = deathSound;
            source.volume = deathVolume;
            source.spatialBlend = 0f;
            source.playOnAwake = false;

            source.Play();

            Destroy(soundObject, deathSound.length);
        }

        StartCoroutine(Dissolve());
    }

    IEnumerator Dissolve()
    {
        float timer = 0f;

        // Запоминаем исходную прозрачность каждого материала.
        float[][] startAlphas =
            new float[runtimeMaterials.Length][];

        for (int i = 0; i < runtimeMaterials.Length; i++)
        {
            startAlphas[i] =
                new float[runtimeMaterials[i].Length];

            for (int j = 0; j < runtimeMaterials[i].Length; j++)
            {
                Material material = runtimeMaterials[i][j];

                if (material == null)
                    continue;

                if (material.HasProperty("_BaseColor"))
                    startAlphas[i][j] =
                        material.GetColor("_BaseColor").a;
                else if (material.HasProperty("_Color"))
                    startAlphas[i][j] =
                        material.GetColor("_Color").a;
            }
        }

        while (timer < dissolveDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                timer / dissolveDuration
            );

            for (int i = 0; i < runtimeMaterials.Length; i++)
            {
                for (int j = 0; j < runtimeMaterials[i].Length; j++)
                {
                    Material material = runtimeMaterials[i][j];

                    if (material == null)
                        continue;

                    if (material.HasProperty("_BaseColor"))
                    {
                        Color color =
                            material.GetColor("_BaseColor");

                        color.a = Mathf.Lerp(
                            startAlphas[i][j],
                            0f,
                            t
                        );

                        material.SetColor("_BaseColor", color);
                    }
                    else if (material.HasProperty("_Color"))
                    {
                        Color color =
                            material.GetColor("_Color");

                        color.a = Mathf.Lerp(
                            startAlphas[i][j],
                            0f,
                            t
                        );

                        material.SetColor("_Color", color);
                    }
                }
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (runtimeMaterials == null)
            return;

        foreach (Material[] materials in runtimeMaterials)
        {
            if (materials == null)
                continue;

            foreach (Material material in materials)
            {
                if (material != null)
                    Destroy(material);
            }
        }
    }
}
