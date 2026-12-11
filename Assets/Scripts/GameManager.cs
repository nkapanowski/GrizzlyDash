using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Rules")]
    public int startingLives = 3;
    public float parTime = 120f;           
    public int allHoneyBonus = 100;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text honeyText;
    public TMP_Text livesText;
    public GameObject endPanel;           
    public TMP_Text endTitleText;
    public TMP_Text endDetailText;

    public bool IsGameOver { get; private set; }

    private int score, honey, totalHoney, lives;
    private float timer;

    void Awake() { Instance = this; }

    void Start()
    {
        lives = startingLives;
        totalHoney = FindObjectsOfType<Collectible>().Length;
        if (endPanel != null) endPanel.SetActive(false);
        UpdateHUD();
    }

    void Update()
    {
        if (!IsGameOver) timer += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddHoney(int points)
    {
        honey++;
        AddScore(points);
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateHUD();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        lives--;
        UpdateHUD();
        if (lives <= 0) EndGame(false);
    }

    public void WinLevel()
    {
        if (IsGameOver) return;
        if (honey >= totalHoney) score += allHoneyBonus;
        score += Mathf.Max(0, Mathf.FloorToInt(parTime - timer)) * 5;
        EndGame(true);
    }

    private void EndGame(bool won)
    {
        IsGameOver = true;
        UpdateHUD();
        if (endPanel != null) endPanel.SetActive(true);
        if (endTitleText != null) endTitleText.text = won ? "You Win!" : "You Lose!";
        if (endDetailText != null)
            endDetailText.text = (won ? "Grizz found the Golden Honey Pot!\n" : "Grizz ran out of lives...\n")
                + $"Score: {score}   Honey: {honey}/{totalHoney}\nPress R to play again";
    }

    private void UpdateHUD()
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (honeyText != null) honeyText.text = $"Honey: {honey}/{totalHoney}";
        if (livesText != null) livesText.text = $"Lives: {Mathf.Max(lives, 0)}";
    }
}
