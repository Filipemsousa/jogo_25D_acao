using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    [Header("Configuração de Vida")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isPlayer = false;

    [Header("Feedback Visual de Dano")]
    public SpriteRenderer spriteRenderer;
    public Color damageFlashColor = Color.yellow; // Seletor de cor no Inspector
    public float flashDuration = 0.15f;

    [Header("Efeito de Morte (se der tempo)")]
    public Sprite deathSprite;                // depois que fizer o sprite do ghost cortado no meio
    public GameObject deathParticlesPrefab;   // Se rolar um sistema Prefab de partículas
    public float deathDelay = 0.25f;          // Tempo mostrando o corte antes de sumir

    [Header("Eventos")]
    public UnityEvent onHealthChanged;
    public UnityEvent onDeath;

    private Color originalColor = Color.white;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        onHealthChanged?.Invoke();

        if (spriteRenderer != null)
            StartCoroutine(DamageFlashRoutine());

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        onHealthChanged?.Invoke();
    }

    private IEnumerator DamageFlashRoutine()
    {
        spriteRenderer.color = damageFlashColor;
        yield return new WaitForSeconds(flashDuration);
        if (spriteRenderer != null && !isDead)
            spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        isDead = true;
        onDeath?.Invoke();

        if (!isPlayer)
        {
            // Desativa colisores para o fantasma cortado não causar mais dano
            foreach (Collider col in GetComponents<Collider>())
                col.enabled = false;

            if (deathSprite != null && spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
                spriteRenderer.sprite = deathSprite;
            }

            if (deathParticlesPrefab != null)
                Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject, deathDelay);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}