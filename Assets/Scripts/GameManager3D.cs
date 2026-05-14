using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager3D : MonoBehaviour
{
    public static GameManager3D Instance;

    [Header("Text")]
    public TMP_Text HealthText;
    public TMP_Text messageText;

    [Header("Intro Message")]

    public string introMessage = "Defeat all enemies!";

    public float introDuration = 3f;

    private bool gameOver = false;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        ShowIntroMessage();
        UpdateHealthUI(5, 5);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void ShowIntroMessage()
    {
        if (messageText != null)
        {
            messageText.text = introMessage;
            Invoke("ClearMessage", introDuration);
        }
    }

    void ClearMessage()
    {
        if (!gameOver && messageText != null)
        {
            messageText.text = "";
        }
    }

    public void Win()
    {
        gameOver = true;
        
        if (messageText != null)
        {
            messageText.text = "You win! Press R to Restart";
        }
    }

    public void Lose()
    {
        gameOver = true;

        if (messageText != null)
        {
            messageText.text = "Game Over! Press R to Restart";
        }
    }

    public void CheckWinCondition()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
        {
            Win();
        }
    }

    public void UpdateHealthUI(int currentHealth, int startingHealth)
    {
        if (currentHealth != 0)
        {
            if (HealthText != null)
            {
                HealthText.text = $"Health: {currentHealth}";
            }
        }
        else
        {
            if (HealthText != null)
            {
                HealthText.text = $"Health: {startingHealth}";
            }
        }
    }


}
