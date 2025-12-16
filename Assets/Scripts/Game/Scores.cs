using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public TextMeshProUGUI scoreText;
    private bool newBestScore = false;
    private BestScoreData bestScoreData = new BestScoreData();
    private int currentScore = 0;

    private string bestScoreKey = "BestScoreData";

    private void Awake()
    {
        if (BinaryDataStream.Exist(bestScoreKey))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    private IEnumerator ReadDataFile()
    {
        bestScoreData = BinaryDataStream.Read<BestScoreData>(bestScoreKey);
        yield return new WaitForEndOfFrame();
        GameEvents.UpdateHighscores(currentScore, bestScoreData.score);
    }

    void Start()
    {
        currentScore = 0;
        newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();        
    }

    private void OnEnable()
    {
        GameEvents.AddScores += AddScores;
        GameEvents.GameOver += SaveBestScores;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= AddScores;
        GameEvents.GameOver -= SaveBestScores;
    }

    public void SaveBestScores(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScoreData, bestScoreKey);
    }

    private void AddScores(int scores)
    {
        currentScore += scores;
        if (currentScore > bestScoreData.score)
         {
            newBestScore = true;
            bestScoreData.score = currentScore;
            SaveBestScores(true);
        }
        UpdateSquareColor();
        GameEvents.UpdateHighscores(currentScore, bestScoreData.score);
        UpdateScoreText();
    }

    private void UpdateSquareColor()
    {
        if (GameEvents.UpdateSquareColor != null && currentScore >= squareTextureData.tresholdVal)
        {
            squareTextureData.UpdateColors(currentScore);
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = currentScore.ToString();
    }

}