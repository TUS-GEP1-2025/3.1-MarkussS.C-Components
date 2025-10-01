using UnityEngine;
using UnityEngine.InputSystem;

public class RandomColorChanger : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            float randomRed = Random.Range(0f, 1f);
            float randomGreen = Random.Range(0f, 1f);
            float randomBlue = Random.Range(0f, 1f);

            Color someColor = new Color(randomRed, randomGreen, randomBlue);

            spriteRenderer.color = someColor;
        }
    }
}