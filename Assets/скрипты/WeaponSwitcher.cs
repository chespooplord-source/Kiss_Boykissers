
using UnityEngine;
using TMPro;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Weapon Slots")]
    public GameObject heartWeapon;
    public GameObject sprayWeapon;

    [Header("Ammo UI")]
    public TMP_Text heartAmmoText;
    public TMP_Text sprayAmmoText;

    private HeartShooter heartShooter;
    private SprayWeapon spray;

    void Awake()
    {
        if (heartWeapon != null)
            heartShooter = heartWeapon.GetComponentInChildren<HeartShooter>(true);

        if (sprayWeapon != null)
            spray = sprayWeapon.GetComponentInChildren<SprayWeapon>(true);
    }

    void Start()
    {
        SelectWeapon(1);
    }

    void Update()
    {
        if (IsAnyWeaponReloading())
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectWeapon(1);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectWeapon(2);
    }

    bool IsAnyWeaponReloading()
    {
        if (heartShooter != null && heartShooter.IsReloading)
            return true;

        if (spray != null && spray.IsReloading)
            return true;

        return false;
    }

    void SelectWeapon(int slot)
    {
        if (heartWeapon != null)
            heartWeapon.SetActive(slot == 1);

        if (sprayWeapon != null)
            sprayWeapon.SetActive(slot == 2);

        if (heartAmmoText != null)
            heartAmmoText.gameObject.SetActive(slot == 1);

        if (sprayAmmoText != null)
            sprayAmmoText.gameObject.SetActive(slot == 2);
    }
}
