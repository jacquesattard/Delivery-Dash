using UnityEngine;
using System.Collections;

public class FloatingPackage : MonoBehaviour
{
    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        StartCoroutine(FloatPackage());
    }

    IEnumerator FloatPackage()
    {
        while (true)
        {
            float movement = Mathf.Sin(Time.time * 2f) * 0.15f;

            transform.position = startPosition + new Vector3(0, movement, 0);

            yield return null;
        }
    }
}