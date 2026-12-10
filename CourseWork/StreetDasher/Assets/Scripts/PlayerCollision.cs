using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool hasCrashed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCrashed)
            return;

        if (other.CompareTag("Obstacle"))
        {
            hasCrashed = true;
            TriggerVibration();
            GameManager.Instance.GameOver();
        }
    }
    private void TriggerVibration()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
    Handheld.Vibrate();
#endif
    }
}
