using UnityEngine;


public class Collectible : MonoBehaviour
{
    public int points = 10;
    public float bobSpeed = 2f, bobHeight = 0.15f;
    private Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.AddHoney(points);
        Destroy(gameObject);
    }
}
