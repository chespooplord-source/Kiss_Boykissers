
using UnityEngine;
using System;

public class HeartShooter : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform muzzlePoint;
    public Transform handTransform;
    public Transform cameraRecoilPivot;
    public GameObject heartPrefab;

    [Header("Shooting")]
    public float fireRate = 0.25f;
    public float projectileSpeed = 30f;
    public float maxDistance = 100f;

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

        if (cameraRecoilPivot != null)
            cameraStartRotation = cameraRecoilPivot.localRotation;

        if (handTransform != null)
            handStartPosition = handTransform.localPosition;
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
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

        // Луч из центра камеры
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 targetPoint =
            ray.origin + ray.direction * maxDistance;

        // Ищем попадание, игнорируя самого игрока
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

        // Направление от точки выстрела к цели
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

        cameraVelocity.x -= cameraKickAmount;
        handVelocity += handKickAmount;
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
