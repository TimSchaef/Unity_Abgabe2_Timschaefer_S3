using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenUI : MonoBehaviour
{
    [Header("UI Root")]
    public GameObject winScreenRoot;   // Panel/Canvas, das ein- und ausgeschaltet wird

    private bool isShown = false;

    private void Awake()
    {
        if (winScreenRoot != null)
            winScreenRoot.SetActive(false);
    }

    public void Show()
    {
        if (winScreenRoot != null)
            winScreenRoot.SetActive(true);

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

    public void OnExitButton()
    {
        // Spiel beenden (im Build)
        Application.Quit();

#if UNITY_EDITOR
        // Im Editor Playmode stoppen
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

