using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text st; // Score Text
    int playerScore; // Player Score so far
    public Text ht; // High Score Text
    int highScore; // High Score so far
    public GameObject pauseMenu;
    public string nextLevel;

    private const string FirstLevel = "Level_1";
    private const float ResultDelay = 5f;
    private static int levelEntryScore;

    public int Score
    {
        get { return playerScore; }
        set
        {
            playerScore = value;
            st.text = "Score: " + playerScore;
        }
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        if (SceneManager.GetActiveScene().name == FirstLevel)
            levelEntryScore = 0;

        Score = levelEntryScore;
        highScore = PlayerPrefs.GetInt("HighScore");
        ht.text = "HighScore: " + highScore;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!pauseMenu.activeSelf);
    }

    public void saveHighScore()
    {
        if (playerScore > highScore)
        {
            highScore = playerScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            ht.text = "HighScore: " + highScore;
        }
    }

    public void Cancel()
    {
        SetPaused(false);
    }

    public void Restart()
    {
        LoadLevel(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        saveHighScore();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void LevelWon()
    {
        if (!string.IsNullOrEmpty(nextLevel))
            StartCoroutine(ContinueAfterResult(nextLevel, Score));
    }

    public void GameOver()
    {
        StartCoroutine(ContinueAfterResult(FirstLevel, 0));
    }

    private void SetPaused(bool paused)
    {
        pauseMenu.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    private IEnumerator ContinueAfterResult(string scene, int entryScore)
    {
        yield return new WaitForSeconds(ResultDelay);
        levelEntryScore = entryScore;
        LoadLevel(scene);
    }

    private void LoadLevel(string scene)
    {
        saveHighScore();
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
