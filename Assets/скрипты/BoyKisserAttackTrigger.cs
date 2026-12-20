
using UnityEngine;

public class BoykisserAttackTrigger : MonoBehaviour
{
    [Header("Attack")]
    public int damage = 1;
    public float attackInterval = 1f;

    private float nextAttackTime;

    void OnTriggerStay(Collider other)
    {
        if (Time.time < nextAttackTime)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(damage);

        nextAttackTime =
            Time.time + attackInterval;
    }
}
