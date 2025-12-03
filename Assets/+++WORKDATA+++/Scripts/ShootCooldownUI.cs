using UnityEngine;
using UnityEngine.UI;

public class ShootCooldownUI : MonoBehaviour
{
    [Header("Referenzen")]
    public PlayerShooting playerShooting;
    public Image fillImage;   // Image-Type: Filled

    private void Update()
    {
        if (playerShooting == null || fillImage == null)
            return;

        // 0 = gerade geschossen, 1 = bereit
        fillImage.fillAmount = playerShooting.CooldownNormalized;
    }
}
