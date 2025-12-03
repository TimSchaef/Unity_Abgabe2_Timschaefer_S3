using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Schuss-Einstellungen")]
    public float range = 20f;
    public float damage = 10f;

    [Tooltip("Zeit in Sekunden zwischen zwei Schüssen")]
    public float shootCooldown = 0.5f;

    [Header("Transforms")]
    public Transform firePoint;        // Mündung
    public Transform rotationCenter;   // Drehpunkt (z.B. Waffe / Hand)
    public LayerMask whatToHit;

    [Header("Effekte")]
    public GameObject muzzleFlashPrefab;

    [Header("Rotation")]
    public float rotationSpeed = 15f;

    private Camera mainCam;
    private float cooldownTimer = 0f;

    // Wert für UI (0 = gerade geschossen, 1 = bereit)
    public float CooldownNormalized
    {
        get
        {
            if (shootCooldown <= 0f) return 1f;
            return 1f - Mathf.Clamp01(cooldownTimer / shootCooldown);
        }
    }

    private void Awake()
    {
        mainCam = Camera.main;

        if (firePoint == null)
            Debug.LogError("PlayerShooting: firePoint ist nicht zugewiesen!");
        if (rotationCenter == null)
            Debug.LogError("PlayerShooting: rotationCenter ist nicht zugewiesen!");
    }

    private void Update()
    {
        // Cooldown runterzählen
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer < 0f) cooldownTimer = 0f;
        }

        RotateFirePointToMouse();
    }

    // ---------- INPUT-Callbacks ----------

    // Für PlayerInput → Behavior = "Invoke Unity Events"
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryShoot();
        }
    }

    // Für PlayerInput → Behavior = "Send Messages"
    public void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            TryShoot();
        }
    }

    // ------------------------------------

    private void TryShoot()
    {
        // Wenn Cooldown noch läuft → nicht schießen
        if (cooldownTimer > 0f)
            return;

        Shoot();
        cooldownTimer = shootCooldown;
    }

    private void RotateFirePointToMouse()
    {
        if (mainCam == null || firePoint == null || rotationCenter == null)
            return;

        Vector3 mouseScreen = Mouse.current != null
            ? (Vector3)Mouse.current.position.ReadValue()
            : Input.mousePosition;

        mouseScreen.z = -mainCam.transform.position.z;

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = 0f;

        Vector2 dir = (mouseWorld - rotationCenter.position);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Quaternion targetRot = Quaternion.Euler(0, 0, angle);

        firePoint.rotation = Quaternion.Lerp(
            firePoint.rotation,
            targetRot,
            Time.deltaTime * rotationSpeed
        );
    }

    private void Shoot()
    {
        if (firePoint == null) return;

        // Mündungsfeuer
        if (muzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            Destroy(flash, 0.5f);
        }

        Vector2 direction = firePoint.right;

        RaycastHit2D hit = Physics2D.Raycast(firePoint.position, direction, range, whatToHit);

        if (hit.collider != null)
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Debug.DrawLine(firePoint.position, hit.point, Color.red, 0.2f);
        }
        else
        {
            Vector3 endPoint = firePoint.position + (Vector3)direction * range;
            Debug.DrawLine(firePoint.position, endPoint, Color.blue, 0.2f);
        }
    }
}


