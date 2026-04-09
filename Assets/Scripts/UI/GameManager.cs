using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Dinero")]
    public int money = 0;
    public TextMeshProUGUI moneyText;

    [Header("Cocos")]
    public int cocos = 10;
    public TextMeshProUGUI cocosText;

    [Header("Rondas")]
    public int currentRound = 1;
    public int targetMoney = 1000;
    public TextMeshProUGUI targetText;
    public TextMeshProUGUI roundText;

    [Header("Paneles")]
    public GameObject losePanel;
    public GameObject winPanel;

    // 🔥 NUEVO: control de bloqueo
    private bool isGameBlocked = false;


    public AudioSource audioSource;
    public AudioClip winSound;
    public AudioClip loseSound;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateMoneyUI();
        UpdateCocosUI();
        UpdateTargetUI();
        UpdateRoundUI();

        losePanel.SetActive(false);
        winPanel.SetActive(false);
    }

    // 💰 DINERO
    public void AddMoney(int amount)
    {
        money += amount;
        UpdateMoneyUI();

        if (money >= targetMoney)
        {
            WinRound();
        }
    }

    void UpdateMoneyUI()
    {
        moneyText.text = "RD$ " + money;
    }

    // 🥥 COCOS
    public void UseCoco()
    {
        cocos--;
        UpdateCocosUI();

        if (cocos <= 0)
        {
            LoseGame();
        }
    }

    public void AddCoco(int amount)
    {
        cocos += amount;
        UpdateCocosUI();
    }

    void UpdateCocosUI()
    {
        cocosText.text = "x" + cocos;
    }

    // 🎯 OBJETIVO
    void UpdateTargetUI()
    {
        targetText.text = "Objetivo: RD$ " + targetMoney;
    }

    // 🔁 RONDAS
    void UpdateRoundUI()
    {
        if (roundText != null)
            roundText.text = "Ronda " + currentRound;
    }

    // 🟢 GANAR
    void WinRound()
    {
        isGameBlocked = true;

        if (audioSource != null && winSound != null)
            audioSource.PlayOneShot(winSound);

        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // ❌ PERDER
    void LoseGame()
    {
        isGameBlocked = true;

        if (audioSource != null && loseSound != null)
            audioSource.PlayOneShot(loseSound);

        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // 🔥 SIGUIENTE RONDA
    public void NextRound()
    {
        isGameBlocked = false; // 🔓 DESBLOQUEA

        Time.timeScale = 1f;

        currentRound++;

        money = 0;
        cocos = 10;

        targetMoney += 500;

        UpdateMoneyUI();
        UpdateCocosUI();
        UpdateTargetUI();
        UpdateRoundUI();

        winPanel.SetActive(false);

        TouristSpawner spawner = FindObjectOfType<TouristSpawner>();

        if (spawner != null)
        {
            spawner.CancelInvoke();
            spawner.InvokeRepeating("SpawnTourist", 1f, Mathf.Max(0.5f, spawner.baseSpawnRate - currentRound * 0.2f));
        }
    }

    // 🔁 REINICIAR
    public void RestartGame()
    {
        isGameBlocked = false; // 🔓 DESBLOQUEA

        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    // 🏠 MENÚ
    public void GoToMenu()
    {
        isGameBlocked = false; // 🔓 DESBLOQUEA

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // 🔥 MÉTODO CLAVE
    public bool IsGameBlocked()
    {
        return isGameBlocked;
    }
}