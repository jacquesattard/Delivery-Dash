using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    [SerializeField] TMP_Text healthText;
    int health = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthText.text = "Health: " + health;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Building") && health > 0)
        {
            health -= 10;
            healthText.text = "Health: " + health;
            Debug.Log("Health: " + health);
        }
    }   
}