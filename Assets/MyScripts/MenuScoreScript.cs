using TMPro;
using UnityEngine;

public class MenuScoreScript : MonoBehaviour
{
    public TextMeshProUGUI text;
    public GameSO gameData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("highScore") == true)
        {
            print("getting highscore pref");
            gameData.highScore = PlayerPrefs.GetInt("highScore");
        }
        else
        {
            print("setting highscore pref");
            PlayerPrefs.SetFloat("highScore", 0);//defualt value - 0 if null
            PlayerPrefs.Save();
        }
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "TOP-SCORE: " + gameData.highScore;
    }
}
