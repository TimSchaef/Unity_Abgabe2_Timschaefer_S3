using UnityEngine;

public class WinZone : MonoBehaviour
{
    public WinScreenUI winScreen;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (winScreen != null)
        {
            winScreen.Show();
        }
        else
        {
            Debug.LogWarning("WinZone: Kein WinScreenUI zugewiesen!");
        }
    }
}
