using System.Collections.Generic;
using UnityEngine;

public class RandomGame : MonoBehaviour
{
    public string RandomSelection(IReadOnlyList<string> options)
    {
        if (options == null || options.Count == 0) return null;
        return options[Random.Range(0, options.Count)];
    }
}
