using UnityEngine;

public class DogCatchAnimScript : MonoBehaviour
{
    DuckSpawnerScript ds;
    PlayerScript plr;
    public SpriteRenderer spr;
    public Sprite blackDuckVersion;
    public Sprite blueDuckVersion;
    public Sprite redDuckVersion;
    public GameSO gameData;
    void Start()
    {
        if (gameData.LastDuckColour == "black")
        {
            spr.sprite = blackDuckVersion;
        }
        if (gameData.LastDuckColour == "blue")
        {
            spr.sprite = blueDuckVersion;
        }
        if (gameData.LastDuckColour == "red")
        {
            spr.sprite = redDuckVersion;
        }
       
        ds = GameObject.FindGameObjectWithTag("DuckSpawner").GetComponent<DuckSpawnerScript>();
        plr = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }
    void AllowDuckToSpawn()
    {
        plr.bullets = 3;
        ds.duckAllowedToSpawn = true;
    }
}
