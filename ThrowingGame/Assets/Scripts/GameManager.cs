using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float timeRemaining;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Canvas gameOver;
    [SerializeField] private Canvas playerUI;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        else
            Destroy(this);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f;

        gameOver.enabled = false;
        playerUI.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining >= 0.0f)
        {
            timeRemaining -= Time.deltaTime;

            timeRemaining = Mathf.Max(timeRemaining, 0f);

            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);

            timerText.text = string.Format("{0}:{1:00}", minutes, seconds);
        }
        if (timeRemaining == 0.0f)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0.0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameOver.enabled = true;
        playerUI.enabled = false;
    }
}
