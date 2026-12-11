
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
        AudioListener.pause = false;
        //audio to stop
        AudioManager.instance.StopSound("GameMUSIC");
        //
        AudioManager.instance.StopSound("GunShot");
        AudioManager.instance.StopSound("DogBark");
        AudioManager.instance.StopSound("WingsFlap");
        AudioManager.instance.StopSound("DeadDuckLanding");
        AudioManager.instance.StopSound("ScoreTick");
        AudioManager.instance.StopSound("Quack");
        AudioManager.instance.StopSound("DuckFall");
        AudioManager.instance.StopSound("LostJINGLE");
        AudioManager.instance.StopSound("WonJINGLE");

        //
        Time.timeScale = 1;
        SceneManager.LoadScene("FrontEnd");
    }

    public void PauseGame()
    {
        AudioManager.instance.PlaySound("PauseBeep");
        //StartCoroutine(PlayPauseMusic(1f));
        PauseMenu.SetActive(true);
        AudioListener.pause = true;
        Time.timeScale = 0;
    }
    /*
    IEnumerator PlayPauseMusic(float secs)
    {
        yield return new WaitForSeconds(secs);
        AudioManager.instance.PlaySound("PauseMenuMUSIC");
    }
    */
    public void ResumeGame()
    {
        //AudioManager.instance.StopSound("PauseMenuMUSIC");
        AudioManager.instance.PlaySound("UIClick");
        PauseMenu.SetActive(false);
        AudioListener.pause = false;
        Time.timeScale = 1;
    }

}
