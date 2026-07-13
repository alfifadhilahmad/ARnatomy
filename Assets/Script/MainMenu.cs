using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Play");
    }

    public void Help()
    {
        SceneManager.LoadScene("Help");
    }

    public void About()
    {
        SceneManager.LoadScene("About");
    }

    public void Exit()
    {
        Debug.Log("Game Telah Keluar");
        Application.Quit();
    }
}