using System.Collections.Generic;
using UnityEngine;

public class AttackHitboxTrigger : MonoBehaviour
{
    public int damage = 25;
    private HashSet<Collider> hitTargets = new HashSet<Collider>();

    private void OnEnable()
    {
        hitTargets.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !hitTargets.Contains(other))
        {
            hitTargets.Add(other);
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage);
        }
    }
}