
using UnityEngine;
using TMPro;

public class SprayWeapon : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem bubbleParticles;
    public CharacterController playerController;

    [Header("Ammo")]
    public int shotsPerMagazine = 1;
    public float reloadTime = 2f;
    public TMP_Text ammoText;

    [Header("Shooting")]
    public float fireCooldown = 0.5f;

    [Header("Forward Movement Bonus")]
    public float forwardSpeedBonus = 3f;

    [Header("Sounds")]
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Range(0f, 1f)]
    public float shootVolume = 0.8f;

    [Range(0f, 1f)]
    public float reloadVolume = 0.8f;

    private int currentAmmo;
    private bool isReloading;

    public bool IsReloading => isReloading;
    private float reloadEndTime;
    private float nextShotTime;

    private Vector3 previousPosition;

    void Start()
    {
        shotsPerMagazine = Mathf.Max(1, shotsPerMagazine);
        currentAmmo = shotsPerMagazine;

        if (playerController != null)
            previousPosition = playerController.transform.position;

        if (bubbleParticles != null)
        {
            var inherit = bubbleParticles.inheritVelocity;
            inherit.enabled = false;
        }

        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading && Time.time >= reloadEndTime)
        {
            currentAmmo = shotsPerMagazine;
            isReloading = false;

            UpdateAmmoUI();

            Debug.Log("Пшик перезаряжен!");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!isReloading && currentAmmo < shotsPerMagazine)
                StartReload();
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!isReloading &&
                currentAmmo > 0 &&
                Time.time >= nextShotTime)
            {
                Shoot();
            }
        }
    }

    void Shoot()
    {
        if (bubbleParticles == null)
            return;

        float forwardBonus = 0f;

        if (playerController != null)
        {
            Vector3 currentPosition =
                playerController.transform.position;

            Vector3 movement =
                (currentPosition - previousPosition) /
                Mathf.Max(Time.deltaTime, 0.0001f);

            float forwardSpeed = Vector3.Dot(
                movement,
                playerController.transform.forward
            );

            if (forwardSpeed > 0f)
                forwardBonus = forwardSpeedBonus;

            previousPosition = currentPosition;
        }

        bubbleParticles.Play();

        if (forwardBonus > 0f && playerController != null)
        {
            ParticleSystem.Particle[] particles =
                new ParticleSystem.Particle[
                    bubbleParticles.main.maxParticles
                ];

            int count = bubbleParticles.GetParticles(particles);

            Vector3 extraVelocity =
                playerController.transform.forward * forwardBonus;

            for (int i = 0; i < count; i++)
            {
                particles[i].velocity += extraVelocity;
            }

            bubbleParticles.SetParticles(particles, count);
        }

        PlaySound2D(shootSound, shootVolume);

        currentAmmo--;
        nextShotTime = Time.time + fireCooldown;

        UpdateAmmoUI();

        Debug.Log("Пшик: зарядов осталось " + currentAmmo);
    }

    void StartReload()
    {
        isReloading = true;
        reloadEndTime = Time.time + reloadTime;

        UpdateAmmoUI();

        PlaySound2D(reloadSound, reloadVolume);

        Debug.Log("Пшик перезаряжается...");
    }

    void UpdateAmmoUI()
    {
        if (ammoText == null)
            return;

        if (isReloading)
        {
            ammoText.text = "Перезагрузка...";
        }
        else
        {
            ammoText.text = currentAmmo + " / " + shotsPerMagazine;
        }
    }

    void PlaySound2D(AudioClip clip, float volume)
    {
        if (clip == null)
            return;

        GameObject soundObject =
            new GameObject("Spray Weapon Sound");

        AudioSource source =
            soundObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;

        source.Play();

        Destroy(soundObject, clip.length);
    }
}
