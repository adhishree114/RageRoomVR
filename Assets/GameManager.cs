using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject replayButton;
    public GameObject replayLabel;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text endText;
    public GameObject endPanel;
    public float timeLeft = 120f;
    public bool running = true;
    int score = 0;

    void Start()
    {
        scoreText.text = "Smashed: 0";
    }

    public void AddScore()
    {
        if (!running) return;
        score++;
        scoreText.text = "Smashed: " + score;
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();

        if (timeLeft <= 0)
        {
            running = false;
            timerText.gameObject.SetActive(false);
            scoreText.gameObject.SetActive(false);
            endText.text = "Time's up!\nYou smashed " + score + " things";
            endPanel.SetActive(true);
            replayButton.SetActive(true);
            replayLabel.SetActive(true);
        }
    }
}