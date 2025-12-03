using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("Referenzen")]
    public EnemyHealth enemyHealth;   // wird automatisch gesucht, wenn leer
    public Transform barFill;         // das „grüne“ Füll-Objekt

    private Vector3 originalScale;

    private void Awake()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }

        if (barFill == null && transform.childCount > 0)
        {
            barFill = transform.GetChild(0);
        }

        if (barFill != null)
            originalScale = barFill.localScale;
    }

    private void LateUpdate()
    {
        if (enemyHealth == null || barFill == null)
            return;

        float ratio = enemyHealth.CurrentHealth / enemyHealth.MaxHealth;
        ratio = Mathf.Clamp01(ratio);

        barFill.localScale = new Vector3(
            originalScale.x * ratio,
            originalScale.y,
            originalScale.z
        );
    }
}

