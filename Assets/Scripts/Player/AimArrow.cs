using UnityEngine;

public class AimArrow : MonoBehaviour
{
    public Transform shootPoint;

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = mousePos - (Vector2)shootPoint.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);

        float distance = direction.magnitude;

        transform.localScale = new Vector3(distance, 0.3f, 1);
    }
}