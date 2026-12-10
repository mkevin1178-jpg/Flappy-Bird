using UnityEngine;
using UnityEngine.UI;

public enum GameState
{
    Ready,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    private const string BestScoreKey = "BestScore";

    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Ready;
    public int CurrentScore { get; private set; }
    public int BestScore { get; private set; }

    [Header("Gameplay References")]
    [SerializeField] private birdCollision bird;
    [SerializeField] private pipeCopy pipeSpawner;
    [SerializeField] private Animator groundAnimator;

    [Header("UI Panels")]
    [SerializeField] private GameObject startScreenPanel;
    [SerializeField] private GameObject gameplayHudPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("UI Text")]
    [SerializeField] private Text hudScoreText;
    [SerializeField] private Text gameOverCurrentScoreText;
    [SerializeField] private Text gameOverBestScoreText;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip scoreClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip flapClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    void Start()
    {
        EnterReadyState();
    }

    public void StartGame()
    {
        if (CurrentState != GameState.Ready) return;

        CurrentState = GameState.Playing;
        SetPanels(startActive: false, hudActive: true, gameOverActive: false);

        if (pipeSpawner != null)
        {
            pipeSpawner.StartSpawning();
        }
    }

    public void AddScore(int amount = 1)
    {
        if (CurrentState != GameState.Playing) return;

        CurrentScore += amount;
        UpdateHudScoreText();

        if (CurrentScore > BestScore)
        {
            BestScore = CurrentScore;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
        }

        PlaySfx(scoreClip);
    }

    public void TriggerGameOver()
    {
        if (CurrentState == GameState.GameOver) return;

        CurrentState = GameState.GameOver;

        if (pipeSpawner != null)
        {
            pipeSpawner.StopSpawning();
        }

        if (groundAnimator != null)
        {
            groundAnimator.speed = 0f;
        }

        if (bird != null)
        {
            bird.StopBird();
        }

        PlaySfx(hitClip);

        if (gameOverCurrentScoreText != null)
        {
            gameOverCurrentScoreText.text = CurrentScore.ToString();
        }

        if (gameOverBestScoreText != null)
        {
            gameOverBestScoreText.text = BestScore.ToString();
        }

        SetPanels(startActive: false, hudActive: false, gameOverActive: true);
    }

    public void RestartGame()
    {
        EnterReadyState();
    }

    public void PlayFlapSfx()
    {
        PlaySfx(flapClip);
    }

    private void EnterReadyState()
    {
        CurrentState = GameState.Ready;
        CurrentScore = 0;
        UpdateHudScoreText();

        if (bird != null)
        {
            bird.ResetBird();
        }

        if (pipeSpawner != null)
        {
            pipeSpawner.ResetSpawner();
        }

        if (groundAnimator != null)
        {
            groundAnimator.speed = 1f;
        }

        SetPanels(startActive: true, hudActive: false, gameOverActive: false);
    }

    private void UpdateHudScoreText()
    {
        if (hudScoreText != null)
        {
            hudScoreText.text = CurrentScore.ToString();
        }
    }

    private void SetPanels(bool startActive, bool hudActive, bool gameOverActive)
    {
        if (startScreenPanel != null) startScreenPanel.SetActive(startActive);
        if (gameplayHudPanel != null) gameplayHudPanel.SetActive(hudActive);
        if (gameOverPanel != null) gameOverPanel.SetActive(gameOverActive);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
