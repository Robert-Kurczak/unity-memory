using TMPro;
using UnityEngine;

public class Ui : MonoBehaviour
{
    [SerializeField]
    private Game game;

    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private TMP_Text timeText;

    private int maxScore = 0;

    private void UpdateScore(int value)
    {
        scoreText.text = $"Wynik: {value} / {maxScore}";
    }

    void Start()
    {
        maxScore = game.GetMaxScore();
        game.OnScoreChanged += UpdateScore;

        UpdateScore(0);
    }

    void Update()
    {
        int seconds = (int)Time.time;

        timeText.text = $"Czas: {seconds / 60:00} : {seconds % 60:00}";
    }
}
