using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InventoryHUDManager : MonoBehaviour
{
    public static InventoryHUDManager Instance { get; private set; }

    [Header("Referências do Jogador")]
    public HealthSystem playerHealth;
    public PlayerCombatMovement playerMovement;

    [Header("Textos da HUD (TextMeshPro)")]
    public TMP_Text healthText;
    public TMP_Text coinsText;

    [Header("Slot 1: Poção de Vida")]
    public Button healthPotionButton;
    public TMP_Text healthPotionCountText;
    public int healAmount = 35;

    [Header("Slot 2: Elixir de Velocidade")]
    public Button speedElixirButton;
    public TMP_Text speedElixirCountText;
    public float speedMultiplier = 1.5f;
    public float elixirDuration = 5f;

    private int coins = 0;
    private int healthPotions = 0;
    private int speedElixirs = 0;
    private bool isSpeedBoostActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (playerHealth != null)
            playerHealth.onHealthChanged.AddListener(UpdateHUD);

        if (healthPotionButton != null)
            healthPotionButton.onClick.AddListener(UseHealthPotion);

        if (speedElixirButton != null)
            speedElixirButton.onClick.AddListener(UseSpeedElixir);

        UpdateHUD();
    }

    void Update()
    {
        bool useSlot1 = false;
        bool useSlot2 = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.qKey.wasPressedThisFrame)
                useSlot1 = true;
            if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame)
                useSlot2 = true;
        }

        if (Gamepad.current != null)
        {
            if (Gamepad.current.leftShoulder.wasPressedThisFrame || Gamepad.current.dpad.up.wasPressedThisFrame)
                useSlot1 = true;
            if (Gamepad.current.rightShoulder.wasPressedThisFrame || Gamepad.current.dpad.down.wasPressedThisFrame)
                useSlot2 = true;
        }
#else
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Q)) useSlot1 = true;
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.E)) useSlot2 = true;
#endif

        if (useSlot1) UseHealthPotion();
        if (useSlot2) UseSpeedElixir();
    }

    public void AddItem(CollectibleItem.ItemType type, int amount)
    {
        switch (type)
        {
            case CollectibleItem.ItemType.Coin:
                coins += amount;
                break;
            case CollectibleItem.ItemType.HealthPotion:
                healthPotions += amount;
                break;
            case CollectibleItem.ItemType.SpeedElixir:
                speedElixirs += amount;
                break;
        }
        UpdateHUD();
    }

    public void UseHealthPotion()
    {
        if (healthPotions <= 0 || playerHealth == null) return;
        if (playerHealth.currentHealth >= playerHealth.maxHealth) return;

        healthPotions--;
        playerHealth.Heal(healAmount);
        UpdateHUD();
    }

    public void UseSpeedElixir()
    {
        if (speedElixirs <= 0 || playerMovement == null || isSpeedBoostActive) return;

        speedElixirs--;
        UpdateHUD();
        StartCoroutine(SpeedBoostRoutine());
    }

    private IEnumerator SpeedBoostRoutine()
    {
        isSpeedBoostActive = true;
        float originalSpeed = playerMovement.moveSpeed;
        playerMovement.moveSpeed = originalSpeed * speedMultiplier;

        yield return new WaitForSeconds(elixirDuration);

        if (playerMovement != null)
            playerMovement.moveSpeed = originalSpeed;

        isSpeedBoostActive = false;
    }

    public void UpdateHUD()
    {
        if (healthText != null && playerHealth != null)
            healthText.text = $"Vida: {playerHealth.currentHealth}/{playerHealth.maxHealth}";

        if (coinsText != null)
            coinsText.text = $"Moedas: {coins}";

        if (healthPotionCountText != null)
            healthPotionCountText.text = healthPotions.ToString();

        if (speedElixirCountText != null)
            speedElixirCountText.text = speedElixirs.ToString();

        if (healthPotionButton != null)
            healthPotionButton.interactable = healthPotions > 0;

        if (speedElixirButton != null)
            speedElixirButton.interactable = speedElixirs > 0 && !isSpeedBoostActive;
    }
}