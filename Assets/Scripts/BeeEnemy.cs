using UnityEngine;


public class BeeEnemy : MonoBehaviour
{
    public Transform pointA, pointB;
    public float speed = 2f;
    public int stompPoints = 25;
    private Transform target;

    void Start() { target = pointB; }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target.position) < 0.05f)
            target = target == pointA ? pointB : pointA;
        GetComponent<SpriteRenderer>().flipX = target.position.x < transform.position.x;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player")) return;
        PlayerController player = col.gameObject.GetComponent<PlayerController>();

        // Stomp if Grizz lands on top of the bee
        bool fromAbove = col.transform.position.y > transform.position.y + 0.4f;
        if (fromAbove)
        {
            GameManager.Instance.AddScore(stompPoints);
            player.Bounce();
            Destroy(gameObject);
        }
        else
        {
            player.TakeDamage();
        }
    }
}
