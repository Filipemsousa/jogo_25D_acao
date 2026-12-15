using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public enum ItemType
    {
        Coin,
        HealthPotion,
        SpeedElixir
    }

    [Header("Configuração do Item")]
    public ItemType itemType = ItemType.Coin;
    public int amount = 1;

    [Header("Flutuação Visual")]
    public float floatAmplitude = 0.12f;
    public float floatSpeed = 2.5f;

    private Vector3 startPos;

    void Start()
    {
        // garantia jogador plano Z=0 
        Vector3 pos = transform.position;
        pos.z = 0f;
        transform.position = pos;
        startPos = pos;
    }

    void Update()
    {
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, startPos.y + offsetY, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (InventoryHUDManager.Instance != null)
                InventoryHUDManager.Instance.AddItem(itemType, amount);

            Destroy(gameObject);
        }
    }
}