
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class PotionInventory : MonoBehaviour
{
    [Header("Inventário")]
    public int potionCount = 0;
    public int healingAmount = 30;

    [Header("Referências da HUD")]
    public GameObject potionSlot;
    public Image potionIcon;
    public TMP_Text potionCountText;

    [Header("Jogador")]
    public PlayerHealth playerHealth;

    [Header("Input")]
    public InputActionReference usePotionAction;

    private void OnEnable()
    {
        if (usePotionAction != null)
            usePotionAction.action.Enable();
    }

    private void OnDisable()
    {
        if (usePotionAction != null)
            usePotionAction.action.Disable();
    }

    private void Start()
    {
        UpdateInventoryUI();
    }

    private void Update()
    {
        if (usePotionAction != null &&
            usePotionAction.action.WasPressedThisFrame())
        {
            UsePotion();
        }
    }

    public void AddPotion()
    {
        potionCount++;

        UpdateInventoryUI();

        Debug.Log("Poção coletada!");
    }

    public void UsePotion()
    {
        if (potionCount <= 0)
            return;

        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            Debug.Log("Vida já está cheia!");
            return;
        }

        playerHealth.Heal(healingAmount);

        potionCount--;

        UpdateInventoryUI();

        Debug.Log("Poção utilizada!");
    }

    private void UpdateInventoryUI()
    {
        bool hasPotion = potionCount > 0;

        potionSlot.SetActive(hasPotion);

        if (hasPotion)
        {
            potionCountText.text = potionCount.ToString();
        }
    }
}
