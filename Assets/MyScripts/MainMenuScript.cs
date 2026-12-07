
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.instance.PlaySound("MainMenuMUSIC");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        AudioManager.instance.StopSound("MainMenuMUSIC");
        SceneManager.LoadScene("Scene1");
    }
}
