using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UImanager : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateTimer(float timer)
    {
        // Clamp para evitar valores negativos en pantalla
        float timerClamped = Mathf.Max(0f, timer);
        timerText.text = "Time: " + timerClamped.ToString("F1");
    }
}
