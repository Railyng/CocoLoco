using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject cocoPrefab;
    public Transform shootPoint;

    public float maxForce = 20f;

    Vector2 startPoint;
    Vector2 endPoint;

    bool isDragging = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            endPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Shoot();

            isDragging = false;
        }
    }

    void Shoot()
    {
        Vector2 direction = startPoint - endPoint;

        float force = Mathf.Clamp(direction.magnitude, 0, maxForce);

        GameObject coco = Instantiate(cocoPrefab, shootPoint.position, Quaternion.identity);

        Rigidbody2D rb = coco.GetComponent<Rigidbody2D>();

        rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }
}