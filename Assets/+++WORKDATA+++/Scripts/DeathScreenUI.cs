using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenUI : MonoBehaviour
{
    [Header("UI Root")]
    public GameObject deathScreenRoot;   

    private bool isShown = false;

    private void Awake()
    {
       
        if (deathScreenRoot != null)
            deathScreenRoot.SetActive(false);
    }

    public void Show()
    {
        if (deathScreenRoot != null)
            deathScreenRoot.SetActive(true);

        Time.timeScale = 0f;  
        isShown = true;
    }

    public void OnRestartButton()
    {
        if (!isShown) return;

        Time.timeScale = 1f;  
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void OnQuitButton()
    {
        
        Application.Quit();

#if UNITY_EDITOR
        
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

