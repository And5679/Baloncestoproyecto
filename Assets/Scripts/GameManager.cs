using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text angleText;
    public TMP_Text powerValueText;
    public Image powerBarFill;

    [Header("Celebration")]
    public GameObject celebrationPanel;
    public ParticleSystem celebrationParticles;

    private int score;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        score = 0;
        UpdateScoreUI();
        UpdatePowerBar(0f, 0f);
        if (celebrationPanel != null)
            celebrationPanel.SetActive(false);
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
        ShowCelebration();
    }

    public void UpdatePowerBar(float normalized, float forceValue)
    {
        if (powerBarFill != null)
            powerBarFill.fillAmount = normalized;

        if (powerValueText != null)
            powerValueText.text = $"Fuerza: {forceValue:F1}";

        if (powerBarFill != null)
            powerBarFill.color = Color.Lerp(
                new Color(0.15f, 0.9f, 0.25f),
                new Color(0.95f, 0.2f, 0.1f),
                normalized);
    }

    public void UpdateAngleDisplay(float angle)
    {
        if (angleText != null)
            angleText.text = $"Ángulo: {angle:F0}°";
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Puntos: {score}";
    }

    private void ShowCelebration()
    {
        if (celebrationPanel != null)
            celebrationPanel.SetActive(true);
        if (celebrationParticles != null)
            celebrationParticles.Play(true);
        CancelInvoke(nameof(HideCelebration));
        Invoke(nameof(HideCelebration), 2.5f);
    }

    private void HideCelebration()
    {
        if (celebrationPanel != null)
            celebrationPanel.SetActive(false);
    }
}
