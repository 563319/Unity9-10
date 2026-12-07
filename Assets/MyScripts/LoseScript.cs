using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseScript : MonoBehaviour
{
    public Animator anim;
    public DuckSpawnerScript dss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void LoseScreen()     // called in duckspawner
    {
        anim.SetBool("active", true);
        dss.duckAllowedToSpawn = false;
        dss.plr.allowedToShoot = false;
        AudioManager.instance.StopSound("GameMUSIC");
        AudioManager.instance.PlaySound("LostJINGLE");

        //show text saying u lost and red panel
        //wait a couple seconds and quit to menu
        StartCoroutine(QuitToMenu(4f));
    }
    IEnumerator QuitToMenu(float secs)
    {
        yield return new WaitForSecondsRealtime(secs);
        AudioManager.instance.StopSound("LostJINGLE");
        Time.timeScale = 1;
        SceneManager.LoadScene("FrontEnd");
    }
   
}
