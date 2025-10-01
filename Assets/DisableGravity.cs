using UnityEngine;

public class GravityDisabler : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
        }
        else
        {
            Debug.LogWarning("RigidBody2D not found *sad face*");
        }
    }
}