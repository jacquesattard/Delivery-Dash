using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class Delivery : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: " + score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [SerializeField] TMP_Text scoreText;
    bool hasPackage = false;
    int score = 0;
    int totalPackages = 3;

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
            scoreText.text = "Score: " + score;
            Debug.Log("Package delivered!");
            Debug.Log("Score: " + score);

            if (score >= totalPackages)
            {
                GetComponent<Driver>().enabled = false;
                Invoke(nameof(Win), 2f);
            }
        }
    }

    void Win()
    {
        SceneManager.LoadScene("Win");
    }
}