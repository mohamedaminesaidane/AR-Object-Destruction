using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    
    public static ScoreManager Instance { get; private set; }
    
    private float totalScore = 0f;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    void Start()
    {
        Debug.Log($"[ScoreManager] Initialized. Instance set: {Instance != null}");
        UpdateScoreDisplay();
    }
    
    public void AddScore(float points)
    {
        totalScore += points;
        Debug.Log($"[ScoreManager] Adding {points:F0} points. New total: {totalScore:F0}");
        UpdateScoreDisplay();
    }
    
    public void ResetScore()
    {
        totalScore = 0f;
        UpdateScoreDisplay();
    }
    
    void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {totalScore:F0}";
    }
}
