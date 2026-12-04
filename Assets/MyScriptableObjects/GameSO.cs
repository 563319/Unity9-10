using UnityEngine;

[CreateAssetMenu(fileName = "GameSO", menuName = "Scriptable Objects/GameSO")]
public class GameSO : ScriptableObject
{
    public int round = 1;
    public int highScore;
    public string LastDuckColour = "";

}
