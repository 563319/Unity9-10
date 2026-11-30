using System.Collections.Generic;
using UnityEngine;
public class DuckUIScript : MonoBehaviour
{
    public PlayerScript plr;
    public DuckSpawnerScript dss;

    public List<GameObject> redDucks = new List<GameObject>();
 

    public void AddDuckKill(int id)
    {
        redDucks[id-1].SetActive(true);
    }
    public void ResetDuckUI()
    {
        for (int i=0; i<redDucks.Count; i++)
        {
            redDucks[i].SetActive(false);
        }
    }
}
