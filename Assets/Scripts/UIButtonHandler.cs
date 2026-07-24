using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonHandler : MonoBehaviour
{
    [SerializeField] private Button UIStartButton;
    [SerializeField] private Button UIShootButton;
    [SerializeField] private Button UIResetButton;

    [SerializeField] private Slider explosionSizeSlider;

    public static event Action OnUIStartButtonClicked;
    public static event Action OnUIShootButtonClicked;
    public static event Action OnUIResetButtonClicked;

    public static float ExplosionMultiplier { get; private set; } = 0.5f;

    void Start()
    {
        UIStartButton.onClick.AddListener(OnStartbuttonClicked);
        UIShootButton.onClick.AddListener(OnShootbuttonClicked);
        UIResetButton.onClick.AddListener(OnResetbuttonClicked);
        UIShootButton.gameObject.SetActive(false);

        if (explosionSizeSlider != null)
        {
            explosionSizeSlider.onValueChanged.AddListener(OnExplosionSliderChanged);
            ExplosionMultiplier = explosionSizeSlider.value;
        }
    }

    void OnStartbuttonClicked()
    {
        OnUIStartButtonClicked?.Invoke();

        UIStartButton.gameObject.SetActive(false);
        UIShootButton.gameObject.SetActive(true);
    }

    void OnShootbuttonClicked()
    {
        OnUIShootButtonClicked?.Invoke();

    }

    void OnResetbuttonClicked()
    {
        OnUIResetButtonClicked?.Invoke();
        UIStartButton.gameObject.SetActive(true);
        UIShootButton.gameObject.SetActive(false);
        
        // Reset score
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();
    }

    void OnExplosionSliderChanged(float value)
    {
        ExplosionMultiplier = value;
    }
}