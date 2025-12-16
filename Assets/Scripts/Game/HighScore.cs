using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    public Image fillInImage;
    public TextMeshProUGUI highScoreText;

    private void OnEnable()
    {
        GameEvents.UpdateHighscores += UpdateHighScoreDisplay;
    }

    private void OnDisable()
    {
        GameEvents.UpdateHighscores -= UpdateHighScoreDisplay;
    }

    private void UpdateHighScoreDisplay(int currentScore, int highScore)
    {
        highScoreText.text = highScore.ToString();
        float fillAmount = (float)currentScore / (float)highScore;
        fillInImage.fillAmount = Mathf.Clamp01(fillAmount);
    }
}
