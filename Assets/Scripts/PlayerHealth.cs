
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth = 100;

    public void Heal(int amount)
    {
        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        Debug.Log("Vida atual: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("Vida atual: " + currentHealth);
    }
}
