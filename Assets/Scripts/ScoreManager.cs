using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    private int _totalPoints = 0;
    private const string SCORE_PREFIX = "Score: ";

    void Start()
    {
        InitializeScore();
    }

    private void InitializeScore()
    {
        ResetPointsToZero();
        RefreshScoreDisplay();
    }

    private void ResetPointsToZero()
    {
        _totalPoints = 0;
    }

    public void AddScore(int pointsToAdd)
    {
        IncrementPoints(pointsToAdd);
        RefreshScoreDisplay();
    }

    private void IncrementPoints(int amount)
    {
        _totalPoints += amount;
    }

    private void RefreshScoreDisplay()
    {
        scoreText.text = FormatScoreText(_totalPoints);
    }

    private string FormatScoreText(int points)
    {
        return SCORE_PREFIX + points;
    }
}