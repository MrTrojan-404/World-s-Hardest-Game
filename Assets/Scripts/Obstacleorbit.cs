using UnityEngine;

public class ObstacleOrbit : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Transform center;       // The point to orbit around
    public float radius = 2f;      // Distance from center
    public float speed = 90f;      // Degrees per second

    [Header("Starting Angle")]
    public float startAngle = 0f;

    private float currentAngle;

    void Start()
    {
        currentAngle = startAngle;
    }

    void Update()
    {
        if (center == null) return;

        currentAngle += speed * Time.deltaTime;

        float x = center.position.x + radius * Mathf.Cos(currentAngle * Mathf.Deg2Rad);
        float y = center.position.y + radius * Mathf.Sin(currentAngle * Mathf.Deg2Rad);

        transform.position = new Vector3(x, y, transform.position.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over");
            other.GetComponent<PlayerController>().ResetToStart();
        }
    }
}