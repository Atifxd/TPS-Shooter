using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Win Screen")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private CanvasGroup winCanvasGroup;
    [SerializeField] private TMP_Text timeText;

    [Header("Game Over Screen")]
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private CanvasGroup gameOverCanvasGroup;
    [SerializeField] private TMP_Text enemiesRemainingText;

    private float gameTime;
    private bool gameEnded = false;
    private int enemiesRemaining;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        enemiesRemaining = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log("GameManager started! Enemies found: " + enemiesRemaining);
    }

    void Update()
    {
        if (!gameEnded)
            gameTime += Time.deltaTime;
    }

    public void EnemyDied()
    {
        enemiesRemaining--;
        enemiesRemaining = Mathf.Max(0, enemiesRemaining);
        UIManager.Instance?.EnemyDied();
        Debug.Log("Enemy died! Remaining: " + enemiesRemaining);

        if (enemiesRemaining <= 0)
        {
            Debug.Log("All enemies dead! Triggering Win!");
            TriggerWin();
        }
    }

    public void PlayerDied()
    {
        Debug.Log("Player died! Triggering Game Over!");
        if (gameEnded) return;
        gameEnded = true;
        StartCoroutine(ShowGameOver());
    }

    private void TriggerWin()
    {
        if (gameEnded) return;
        gameEnded = true;
        StartCoroutine(ShowWin());
    }

    private IEnumerator ShowWin()
    {
        yield return new WaitForSeconds(1f);

        winCanvas.SetActive(true);
        winCanvasGroup.alpha = 0f;

        int minutes = Mathf.FloorToInt(gameTime / 60f);
        int seconds = Mathf.FloorToInt(gameTime % 60f);
        timeText.text = "TIME: " + minutes + ":" + seconds.ToString("00");

        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            winCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed);
            yield return null;
        }

        winCanvasGroup.alpha = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    private IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(1f);

        gameOverCanvas.SetActive(true);
        gameOverCanvasGroup.alpha = 0f;
        enemiesRemainingText.text = "ENEMIES REMAINING: " + enemiesRemaining;

        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            gameOverCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed);
            yield return null;
        }

        gameOverCanvasGroup.alpha = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}