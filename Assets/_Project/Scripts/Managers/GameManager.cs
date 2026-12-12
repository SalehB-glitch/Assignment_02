using TMPro;
using UnityEngine;

// Singleton Game Manager - shows "You Won" / "You Lose" in the middle of the screen.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("Messages")]
    [SerializeField] private string winMessage = "You Won";
    [SerializeField] private string loseMessage = "You Lose";
    [SerializeField] private Color winColor = Color.green;
    [SerializeField] private Color loseColor = Color.red;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (resultText == null)
            Debug.LogError($"{name}: resultText is not assigned.");

        if (resultPanel != null)
            resultPanel.SetActive(false);
        else if (resultText != null)
            resultText.gameObject.SetActive(false);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public void ShowResult(bool playerWon)
    {
        // only the first result counts
        if (isGameOver)
            return;

        isGameOver = true;

        if (resultText != null)
        {
            resultText.text = playerWon ? winMessage : loseMessage;
            resultText.color = playerWon ? winColor : loseColor;
            resultText.gameObject.SetActive(true);
        }

        if (resultPanel != null)
            resultPanel.SetActive(true);

        Debug.Log(playerWon ? "Player won!" : "Player lost!");
    }
}
