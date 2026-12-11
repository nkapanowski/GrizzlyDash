using UnityEngine;
using TMPro;

public class NPCHint : MonoBehaviour
{
    [TextArea] public string message = "Hoo-hoo! Jump on the bees to defeat them, little Grizz!";
    public GameObject hintPanel;   // shared UI panel, disabled at start
    public TMP_Text hintText;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        hintText.text = "Old Owl: " + message;
        hintPanel.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) hintPanel.SetActive(false);
    }
}