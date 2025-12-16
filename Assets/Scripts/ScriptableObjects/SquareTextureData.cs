using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class SquareTextureData : ScriptableObject
{
    [System.Serializable]
    public class TextureData
    {
        public Sprite texture;
        public Config.SquareColor squareColor;
    } 

    public int tresholdVal = 10;
    private const int StartTreshholdVal = 10;
    public List<TextureData> activeSquareTextures;

    public Config.SquareColor currentColor;
    private Config.SquareColor nextColor;

    public int GetCurrentColorIndex()
    {
        var currentIndex = 0;

        for (int i = 0; i < activeSquareTextures.Count; i++)
        {
            if (activeSquareTextures[i].squareColor == currentColor)
            {
                currentIndex = i;
                break;
            }
        }

        return currentIndex;
    }

    public void UpdateColors(int current_score)
    {
        currentColor = nextColor;
        var currentColorIndex = GetCurrentColorIndex();

        if (currentColorIndex == activeSquareTextures.Count - 1)
        {
            nextColor = activeSquareTextures[0].squareColor;
        }
        else
        {
            nextColor = activeSquareTextures[currentColorIndex + 1].squareColor;
        }

        tresholdVal = StartTreshholdVal + current_score;
    }

    public void SetStartColor()
    {
        tresholdVal = StartTreshholdVal;
        currentColor = activeSquareTextures[0].squareColor;
        nextColor = activeSquareTextures[1].squareColor;
    }

    private void Awake()
    {
        SetStartColor();
    }

    private void OnEnable()
    {
        SetStartColor();
    }
}
