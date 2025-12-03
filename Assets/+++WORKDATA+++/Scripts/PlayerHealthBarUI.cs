using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("Referenzen")]
    public PlayerHealth playerHealth;
    public Image fillImage;   // Image-Type: Filled

    private void Update()
    {
        if (playerHealth == null || fillImage == null)
            return;

        float ratio = playerHealth.CurrentHealth / playerHealth.MaxHealth;
        fillImage.fillAmount = ratio;
    }
}
