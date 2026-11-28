using TMPro;
using UnityEngine;

public class MenuScoreScript : MonoBehaviour
{
    public TextMeshProUGUI text;
    public GameSO gameData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "TOP-SCORE: " + gameData.highScore;
    }
}
