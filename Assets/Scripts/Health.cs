using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    [SerializeField] TMP_Text healthText;
    int health = 100;
    SpriteRenderer sprite;
    float flashTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthText.text = "Health: " + health;
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;

            if (flashTimer <= 0)
            {
                sprite.color = Color.white;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Building") && health > 0)
        {
            health -= 10;
            sprite.color = Color.red;
            flashTimer = 0.3f;
            healthText.text = "Health: " + health;
            Debug.Log("Health: " + health);

            if (health <= 0)
            {
                GetComponent<Driver>().enabled = false;
                Invoke(nameof(GameOver), 2f);
            }
        }
    }   

    void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }
}