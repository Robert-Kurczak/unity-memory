using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    [SerializeField]
    private Board board;

    [SerializeField]
    private float checkSeconds = 1.5F;

    [SerializeField]
    private Tile firstTile;

    [SerializeField]
    private Tile secondTile;

    private bool isChecking = false;
    private int score = 0;

    private void HandleFirstClick(Tile tile)
    {
        firstTile = tile;
        firstTile.Show();
    }

    private void HandleSecondClick(Tile tile)
    {
        secondTile = tile;
        secondTile.Show();
    }

    private void CheckIfMatches()
    {
        if (firstTile.GetId() == secondTile.GetId())
        {
            score += 2;
            OnScoreChanged(score);

            firstTile.OnClicked -= HandleTileClick;
            secondTile.OnClicked -= HandleTileClick;
        }
        else
        {
            firstTile.Hide();
            secondTile.Hide();
        }

        firstTile = null;
        secondTile = null;

        isChecking = false;
    }

    private void HandleTileClick(Tile tile)
    {
        if (isChecking) return;
        if (tile == firstTile) return;

        if (firstTile == null)
        {
            HandleFirstClick(tile);
        }
        else
        {
            HandleSecondClick(tile);

            isChecking = true;
            Invoke("CheckIfMatches", checkSeconds);
        }
    }

    private void SubscribeToTileEvents()
    {
        board.GetTiles().ForEach(
            tile => { tile.OnClicked += HandleTileClick; }
        );
    }

    void Start()
    {
        StopGame();
        SubscribeToTileEvents();
    }

    public event Action<int> OnScoreChanged;

    public int GetMaxScore()
    {
        return board.GetTiles().Count;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartGame()
    {
        Time.timeScale = 1;
    }

    public void StopGame()
    {
        Time.timeScale = 0;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
