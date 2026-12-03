using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreCount;

    [SerializeField]
    private TextMeshProUGUI _highScoreCount;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnHighScoreChanged += UpdateHighScore;

            UpdateScore(GameManager.Instance.Score);
            UpdateHighScore(GameManager.Instance.HighScore);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnHighScoreChanged -= UpdateHighScore;
        }
    }

    private void UpdateScore(int newScore)
    {
        _scoreCount.text = newScore.ToString();
        Debug.Log("Счет обновился");     
    }
    
    private void UpdateHighScore(int newHighScore)
    {
        _highScoreCount.text = newHighScore.ToString();
        Debug.Log("Рекорд обновился");
    }
}
