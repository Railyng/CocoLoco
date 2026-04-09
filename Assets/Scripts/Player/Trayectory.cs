using UnityEngine;

public class Trajectory : MonoBehaviour
{
    public GameObject pointPrefab;
    public int numberOfPoints = 15;
    public float spaceBetweenPoints = 0.2f;

    public Transform shootPoint;
    public PlayerShoot playerShoot;

    private GameObject[] points;

    void Start()
    {
        points = new GameObject[numberOfPoints];

        for (int i = 0; i < numberOfPoints; i++)
        {
            points[i] = Instantiate(pointPrefab, transform.position, Quaternion.identity);
        }
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (mousePos - (Vector2)shootPoint.position).normalized;

        float force = playerShoot.GetForcePercent() * playerShoot.maxForce;

        for (int i = 0; i < numberOfPoints; i++)
        {
            float t = i * spaceBetweenPoints;

            Vector2 pos =
                (Vector2)shootPoint.position +
                direction * force * t +
                0.5f * Physics2D.gravity * t * t;

            points[i].transform.position = pos;
        }
    }
}