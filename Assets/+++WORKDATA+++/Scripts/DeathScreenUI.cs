using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenUI : MonoBehaviour
{
    [Header("UI Root")]
    public GameObject deathScreenRoot;   // Canvas/Panel, das ein- und ausgeschaltet wird

    private bool isShown = false;

    private void Awake()
    {
        // Death Screen beim Start verstecken
        if (deathScreenRoot != null)
            deathScreenRoot.SetActive(false);
    }

    public void Show()
    {
        if (deathScreenRoot != null)
            deathScreenRoot.SetActive(true);

        Time.timeScale = 0f;  // Spiel pausieren
        isShown = true;
    }

    public void OnRestartButton()
    {
        if (!isShown) return;

        Time.timeScale = 1f;  // Zeit wieder normal
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void OnQuitButton()
    {
        // In einem Build beendet das das Spiel
        Application.Quit();

#if UNITY_EDITOR
        // Im Editor Spielmodus stoppen
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

