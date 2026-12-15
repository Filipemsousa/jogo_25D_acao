using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(HealthSystem))]
public class EnemyChaser25D : MonoBehaviour
{
    [Header("Movimento e Dano")]
    public float moveSpeed = 3.2f;
    public int contactDamage = 15;
    public float damageInterval = 1.0f;

    [Header("Drop ao Morrer (Opcional)")]
    public GameObject[] dropPrefabs;
    [Range(0f, 1f)] public float dropChance = 0.6f;

    private Transform playerTarget;
    private Rigidbody rb;
    private HealthSystem healthSystem;
    private float lockedZ;
    private float nextDamageTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        healthSystem = GetComponent<HealthSystem>();
        lockedZ = transform.position.z;
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerTarget = playerObj.transform;

        healthSystem.onDeath.AddListener(HandleDrop);
    }

    void FixedUpdate()
    {
        if (playerTarget == null) return;

        // Persegue o jogador apenas no plano XY (ignora profundidade Z)
        Vector2 currentXY = new Vector2(transform.position.x, transform.position.y);
        Vector2 targetXY = new Vector2(playerTarget.position.x, playerTarget.position.y + 1.0f);
        Vector2 dir = (targetXY - currentXY).normalized;

        rb.linearVelocity = new Vector3(dir.x * moveSpeed, dir.y * moveSpeed, 0f);

        // Mantém travado no mesmo plano Z do jogador
        Vector3 pos = transform.position;
        pos.z = lockedZ;
        transform.position = pos;

        // Vira o sprite na direção do jogador
        if (dir.x > 0.05f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (dir.x < -0.05f)
            transform.localScale = new Vector3(-1f, 1f, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamagePlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryDamagePlayer(other);
    }

    private void TryDamagePlayer(Collider other)
    {
        if (other.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(contactDamage);
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }

    private void HandleDrop()
    {
        if (dropPrefabs != null && dropPrefabs.Length > 0 && Random.value <= dropChance)
        {
            int index = Random.Range(0, dropPrefabs.Length);
            if (dropPrefabs[index] != null)
                Instantiate(dropPrefabs[index], transform.position, Quaternion.identity);
        }
    }
}