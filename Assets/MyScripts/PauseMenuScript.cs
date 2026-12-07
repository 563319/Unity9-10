
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{
    public GameObject PauseMenu;
    public GameSO gameData;
    // Update is called once per frame
    void Update()
    {
        
    }
    public void GoToMenu()
    {
        AudioManager.instance.PlaySound("UIClick");
        print("high score: " + gameData.highScore);
        PlayerPrefs.SetInt("highScore", gameData.highScore);
        PlayerPrefs.Save();
        Time.timeScale = 1;
        SceneManager.LoadScene("FrontEnd");
    }

    public void PauseGame()
    {
        AudioManager.instance.PlaySound("PauseBeep");
        PauseMenu.SetActive(true);
        AudioListener.pause = true;
        Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        AudioManager.instance.PlaySound("UIClick");
        PauseMenu.SetActive(false);
        AudioListener.pause = false;
        Time.timeScale = 1;
    }

}
