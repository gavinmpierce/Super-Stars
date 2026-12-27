using System.Collections;
using UnityEngine;

public class ChargeController : MonoBehaviour
{
    [SerializeField] float duration = 3f;

    public void Charge(Vector3 start, Vector3 end)
    {
        StopAllCoroutines();
        StartCoroutine(Move(start, end));
    }

    IEnumerator Move(Vector3 start, Vector3 end)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float p = t / duration;
            transform.position = Vector3.Lerp(start, end, p * p); // speeds up
            yield return null;
        }
        transform.position = end;
    }
}