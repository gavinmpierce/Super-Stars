using System.Collections.Generic;
using UnityEngine;

public class RandomGame : MonoBehaviour
{
    public string RandomSelection(List<string> listOfShit) 
    { 
        int index = Random.Range(0, listOfShit.Count);
        string choice = listOfShit[index];
        return choice;
    }
}
