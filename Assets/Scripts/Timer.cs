using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public Main main;
    public float time;
    public TextMeshProUGUI timerText;
    // Update is called once per frame
    void Update()
    {
        time = main.RemainingTime;
        timerText.text = time.ToString("F2");
    }
}
