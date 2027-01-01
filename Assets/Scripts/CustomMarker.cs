using UnityEngine;
using System.Collections;

public class CustomerMarker : MonoBehaviour
{
    SpriteRenderer sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        StartCoroutine(ChangeColour());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ChangeColour()
    {
        while (true)
        {
            sprite.color = Color.yellow;
            yield return new WaitForSeconds(1f);

            sprite.color = Color.cyan;
            yield return new WaitForSeconds(1f);
        }
    }
}