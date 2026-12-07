using UnityEngine;

public class DogIntroScript : MonoBehaviour
{
    public PlayerScript plr;
    public DuckSpawnerScript dss;
    public Animator anim;
    private void Start()
    {
        
        AudioManager.instance.PlaySound("DogBark");
    }
    public void AnimOFF()
    {
        anim.SetBool("active", false);
    }
    public void AnimON()
    {
        anim.SetBool("active", true);
    }
    public void StartRound()
    {
        AudioManager.instance.StopSound("WonJINGLE");
        AudioManager.instance.PlaySound("GameMUSIC");
        dss.duckAllowedToSpawn = true;
        plr.allowedToShoot = true;
        AnimOFF();
    }
    public void PlayBarkSFX()
    {
        AudioManager.instance.PlaySound("DogBark");
    }
}
