using UnityEngine;

// Invisible trigger in the middle of a pipe gap. Gives one point when the player flies through.
public class ScoreZone : MonoBehaviour
{
    bool used;

    public void Collect()
    {
        if (used) return;
        used = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1);
        }
    }
}
