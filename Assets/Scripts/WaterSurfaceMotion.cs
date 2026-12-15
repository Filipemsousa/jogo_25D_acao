using UnityEngine;

public class WaterSurfaceMotion : MonoBehaviour
{
    public float waveHeight = 0.03f;
    public float waveSpeed = 1.5f;
    private float baseY;

    void Start() => baseY = transform.position.y;

    void Update()
    {
        Vector3 pos = transform.position;
        pos.y = baseY + Mathf.Sin(Time.time * waveSpeed) * waveHeight;
        transform.position = pos;
    }
}