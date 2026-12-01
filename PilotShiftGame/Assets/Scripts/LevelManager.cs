using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void LoadLevel(string levelName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelName);
    }

    public void LoadMainMenu()
    {
        LoadLevel("Main Menu");
    }

    public void LoadFinishScreen()
    {
        LoadLevel("Finish Screen");
    }

    public void LoadLevel1()
    {
        LoadLevel("Level 1");
    }
    

    public void QuitGame()
    {
        Application.Quit();
    }
}