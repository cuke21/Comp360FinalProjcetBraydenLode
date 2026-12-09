using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public Main main;
    public Draw draw;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI lastShapeText;
    public TextMeshProUGUI lastBestScoreText;
    
    void Update()
    {
        scoreText.text = main.score.ToString("F2");
        lastShapeText.text = main.lastShape.ToString();
        lastBestScoreText.text = main.lastScoreMax.ToString("F2");
    }
}
