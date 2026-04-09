using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject cocoPrefab;
    public Transform shootPoint;

    public AudioSource audioSource;
    public AudioClip shootSound;

    public float maxForce = 15f;
    public float maxDistance = 5f;

    private float currentForce;

    void Update()
    {
        // 🚨 BLOQUEAR INPUT SI EL JUEGO ESTÁ PAUSADO POR PANEL
        if (GameManager.Instance != null && GameManager.Instance.IsGameBlocked())
            return;

        UpdateForce();

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void UpdateForce()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float distance = Vector2.Distance(mousePos, shootPoint.position);

        float percent = Mathf.Clamp01(distance / maxDistance);

        currentForce = percent * maxForce;
    }

    void Shoot()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.UseCoco();

        // 🔊 SONIDO DISPARO
        if (audioSource != null && shootSound != null)
            audioSource.PlayOneShot(shootSound);

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)shootPoint.position).normalized;

        GameObject coco = Instantiate(cocoPrefab, shootPoint.position, Quaternion.identity);

        Rigidbody2D rb = coco.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.AddForce(direction * currentForce, ForceMode2D.Impulse);
        }
    }

    public float GetForcePercent()
    {
        return currentForce / maxForce;
    }
}