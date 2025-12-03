using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    public float contactDamage = 10f;
    public float damageInterval = 0.5f; // Zeit zwischen Treffern

    private float lastDamageTime = 0f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        if (Time.time >= lastDamageTime + damageInterval)
        {
            PlayerHealth health = collision.collider.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(contactDamage);
            }

            lastDamageTime = Time.time;
        }
    }
}

