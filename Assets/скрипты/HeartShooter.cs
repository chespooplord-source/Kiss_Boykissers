
using UnityEngine;
using System;
using System.Collections;
using TMPro;

public class HeartShooter : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform muzzlePoint;
    public Transform handTransform;
    public Transform cameraRecoilPivot;
    public GameObject heartPrefab;
    public AudioSource audioSource;
    public AudioClip shootSound;

    [Header("Shooting")]
    public float fireRate = 0.25f;
    public float projectileSpeed = 30f;
    public float maxDistance = 100f;

    [Header("Ammo")]
    public int magazineSize = 12;
    public float reloadTime = 1.5f;
    public TMP_Text ammoText;

    [Header("Reload Sound")]
    public AudioClip reloadSound;
    [Range(0f, 1f)]
    public float reloadVolume = 0.8f;

    private int currentAmmo;
    private bool isReloading = false;

    public bool IsReloading => isReloading;

    [Header("Heart Rotation")]
    public Vector3 heartRotationOffset = Vector3.zero;

    [Header("Camera Recoil")]
    public float cameraKickAmount = 2f;
    public float cameraSpring = 100f;
    public float cameraDamping = 15f;

    [Header("Hand Recoil")]
    public float handKickAmount = 0.06f;
    public float handSpring = 120f;
    public float handDamping = 15f;

    [Header("Aim")]
    public LayerMask aimMask = ~0;

    private float nextFireTime;

    private Quaternion cameraStartRotation;
    private Vector3 handStartPosition;

    private Vector3 cameraOffset;
    private Vector3 cameraVelocity;

    private float handOffset;
    private float handVelocity;

    private Transform playerRoot;

    void Start()
    {
        playerRoot = transform.root;

        magazineSize = Mathf.Max(1, magazineSize);
        currentAmmo = magazineSize;

        if (cameraRecoilPivot != null)
            cameraStartRotation = cameraRecoilPivot.localRotation;

        if (handTransform != null)
            handStartPosition = handTransform.localPosition;

        UpdateAmmoUI();
    }

    void Update()
    {
        // Если оружие выключено, оно не обрабатывает ввод.
        if (!gameObject.activeInHierarchy)
            return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!isReloading && currentAmmo < magazineSize)
            {
                StartCoroutine(Reload());
            }
        }

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            if (!isReloading)
            {
                if (currentAmmo > 0)
                {
                    Shoot();
                }
                else
                {
                    handVelocity += handKickAmount;
                }
            }

            nextFireTime = Time.time + fireRate;
        }

        UpdateCameraRecoil();
        UpdateHandRecoil();
    }

    void Shoot()
    {
        if (playerCamera == null ||
            muzzlePoint == null ||
            heartPrefab == null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 targetPoint =
            ray.origin + ray.direction * maxDistance;

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            maxDistance,
            aimMask,
            QueryTriggerInteraction.Ignore
        );

        Array.Sort(hits, (a, b) =>
            a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == playerRoot)
                continue;

            targetPoint = hit.point;
            break;
        }

        Vector3 direction =
            (targetPoint - muzzlePoint.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion rotation =
            Quaternion.LookRotation(direction) *
            Quaternion.Euler(heartRotationOffset);

        GameObject heart = Instantiate(
            heartPrefab,
            muzzlePoint.position,
            rotation
        );

        HeartProjectile projectile =
            heart.GetComponent<HeartProjectile>();

        if (projectile != null)
        {
            projectile.Launch(
                direction,
                projectileSpeed,
                playerRoot
            );
        }

        currentAmmo--;
        UpdateAmmoUI();

        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        cameraVelocity.x -= cameraKickAmount;
        handVelocity += handKickAmount;
    }

    IEnumerator Reload()
    {
        isReloading = true;
        UpdateAmmoUI();

        if (reloadSound != null)
        {
            AudioSource.PlayClipAtPoint(
                reloadSound,
                transform.position,
                reloadVolume
            );
        }

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        isReloading = false;

        UpdateAmmoUI();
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
            ammoText.text = currentAmmo + " / " + magazineSize;
        }
    }

    void UpdateCameraRecoil()
    {
        if (cameraRecoilPivot == null)
            return;

        float dt = Time.deltaTime;

        cameraVelocity -= cameraOffset * cameraSpring * dt;
        cameraVelocity *= Mathf.Exp(-cameraDamping * dt);

        cameraOffset += cameraVelocity * dt;

        cameraRecoilPivot.localRotation =
            cameraStartRotation *
            Quaternion.Euler(cameraOffset);
    }

    void UpdateHandRecoil()
    {
        if (handTransform == null)
            return;

        float dt = Time.deltaTime;

        handVelocity -= handOffset * handSpring * dt;
        handVelocity *= Mathf.Exp(-handDamping * dt);

        handOffset += handVelocity * dt;

        handTransform.localPosition =
            handStartPosition +
            Vector3.up * handOffset;
    }
}
