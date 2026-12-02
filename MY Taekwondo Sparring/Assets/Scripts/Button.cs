using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public GameObject PauseButton;
    public GameObject PausePanel;
    public GameObject PlayerScoreboard;
    public GameObject OpponentScoreboard;
    // Start is called before the first frame update
    void Start()
    {
        PauseButton.SetActive(true);
        PausePanel.SetActive(false);
        PlayerScoreboard.SetActive(true);
        OpponentScoreboard.SetActive(true);
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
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

    public void LoadPanel()
    {
        
    }
}
