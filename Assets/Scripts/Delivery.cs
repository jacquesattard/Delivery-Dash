using UnityEngine;

public class Delivery : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    bool hasPackage = false;
    int score = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pickup") && !hasPackage)
        {
            hasPackage = true;
            Destroy(other.gameObject);
            Debug.Log("Package collected!");
        }
        else if (other.CompareTag("Customer") && hasPackage)
        {
            hasPackage = false;
            score++;
            Debug.Log("Package delivered!");
            Debug.Log("Score: " + score);
        }
    }
}
