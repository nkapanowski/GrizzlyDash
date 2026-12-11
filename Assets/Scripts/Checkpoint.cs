using UnityEngine;


public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        other.GetComponent<PlayerController>().SetCheckpoint(transform.position);
        GetComponent<SpriteRenderer>().color = Color.green;
    }
}
