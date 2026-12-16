using UnityEngine;

public class DroneEnemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public int life = 150;
    public float moveSpeed = 5f;
    public float turnSpeed = 6f;

    [Header("Hovering (No Animator Needed!)")]
    public float hoverHeightOffset = 2.5f; // How high above the player it floats
    public float bobSpeed = 3f;
    public float bobAmount = 0.35f;

    [Header("Combat")]
    public Transform player;
    public float detectionRange = 30f;
    public float preferredDistance = 10f; // Stops here so it shoots from afar
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 20f;
    public float fireRate = 1.5f;

    [Header("Audio (Optional)")]
    public AudioSource shootSound;
    public AudioSource hurtSound;

    private float nextFireTime = 0f;
    private float startY;

    void Start()
    {
        startY = transform.position.y;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return;

        // 1. Smoothly look at the player
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        if (dirToPlayer != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dirToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        Vector3 targetPos = transform.position;
        if (dist > preferredDistance)
        {
            Vector3 flatDir = new Vector3(dirToPlayer.x, 0f, dirToPlayer.z).normalized;
            targetPos += flatDir * moveSpeed * Time.deltaTime;
        }
        else if (dist < preferredDistance * 0.6f)
        {
            Vector3 flatDir = new Vector3(dirToPlayer.x, 0f, dirToPlayer.z).normalized;
            targetPos -= flatDir * (moveSpeed * 0.5f) * Time.deltaTime;
        }

        float desiredY = player.position.y + hoverHeightOffset + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        targetPos.y = Mathf.Lerp(transform.position.y, desiredY, 3f * Time.deltaTime);
        transform.position = targetPos;

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

        private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null || player == null) return;

        Vector3 targetPoint = player.position + Vector3.up * 1f;
        Vector3 aimDirection = (targetPoint - firePoint.position).normalized;
        Quaternion aimRotation = Quaternion.LookRotation(aimDirection);

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, aimRotation);

        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = aimDirection * projectileSpeed;
        }

        if (shootSound != null && shootSound.clip != null)
        {
            shootSound.pitch = Random.Range(0.9f, 1.1f);
            shootSound.PlayOneShot(shootSound.clip);
        }
    }


    public void TakeDamage(int amount)
    {
        life -= amount;

        FlashOnHit flash = GetComponent<FlashOnHit>();
        if (flash != null) flash.TriggerFlash();

        if (hurtSound != null && hurtSound.clip != null)
        {
            hurtSound.pitch = Random.Range(0.85f, 1.15f);
            hurtSound.PlayOneShot(hurtSound.clip);
        }

        if (life <= 0)
        {
            Destroy(gameObject);
        }
    }
}
