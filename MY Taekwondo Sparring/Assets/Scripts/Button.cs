using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Button : MonoBehaviour
{
    public float timer = 90;
    public GameObject PauseButton;
    public GameObject PausePanel;
    public GameObject PlayerScoreboard;
    public GameObject OpponentScoreboard;
    //public GameObject Round2StartButton;
    public TextMeshProUGUI timerText;
    // Start is called before the first frame update
    void Start()
    {
        PauseButton.SetActive(true);
        PausePanel.SetActive(false);
        PlayerScoreboard.SetActive(true);
        OpponentScoreboard.SetActive(true);
        //Round2StartButton.SetActive(false);
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        //timerText.text = Mathf.FloorToInt(timer).ToString();
        float displayTime = Mathf.Max(0, timer);

        int minutes = Mathf.FloorToInt(displayTime / 60);
        int seconds = Mathf.FloorToInt(displayTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        if (timer <= 0)
        {
            Time.timeScale = 0;
            //Invoke("Round2", 3);
        }
    }

    public void StartClick()
    {
        SceneManager.LoadScene(2);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Pause()
    {
        //turn this off
        PauseButton.SetActive(false);
        //turn panel on
        PausePanel.SetActive(true);
        PlayerScoreboard.SetActive(false);
        OpponentScoreboard.SetActive(false);
        //pause game
        Time.timeScale = 0;
    }

    public void Continue()
    {
        PausePanel.SetActive(false);
        PauseButton.SetActive(true);
        PlayerScoreboard.SetActive(true);
        OpponentScoreboard.SetActive(true);
        Time.timeScale = 1;
    }

    //public void Round2()
    //{
        //Round2StartButton.SetActive(true);
    //}
}
