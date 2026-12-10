using UnityEngine;

// Scrolls a pipe pair toward the player and removes it once it is off screen.
public class Pipe : MonoBehaviour
{
    public float speed = 4f;
    public float killX = -16f;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x < killX)
        {
            Destroy(gameObject);
        }
    }
}
