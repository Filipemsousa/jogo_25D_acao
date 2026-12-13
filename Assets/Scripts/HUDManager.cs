
using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Referências")]
    public PlayerHealth playerHealth;

    [Header("Textos da HUD")]
    public TMP_Text healthText;
    public TMP_Text coinsText;

    private int coins = 0;

    void Start()
    {
        UpdateHUD();
    }

    void Update()
    {
        UpdateHUD();
    }

    public void UpdateHUD()
    {
        if (playerHealth != null && healthText != null)
        {
            healthText.text =
                "Vida: " + playerHealth.currentHealth;
        }

        if (coinsText != null)
        {
            coinsText.text = "Moedas: " + coins;
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateHUD();
    }
}
