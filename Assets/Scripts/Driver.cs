using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    float moveSpeed = 5f;
    float rotationSpeed = 150f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(0, -moveSpeed * Time.deltaTime, 0);
        }

        if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(0, moveSpeed * Time.deltaTime, 0);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }
}
