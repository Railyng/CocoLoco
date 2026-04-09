using UnityEngine;

public class TouristSpawner : MonoBehaviour
{
    public GameObject dominicano;
    public GameObject normal;
    public GameObject gringo;
    public GameObject crucerista;
    public GameObject politur;

    public float baseSpawnRate = 2f;

    public float leftX = -8f;
    public float rightX = 8f;

    public float minY = -2f;
    public float maxY = 2f;

    void Start()
    {
        InvokeRepeating("SpawnTourist", 1f, baseSpawnRate);
    }

    void SpawnTourist()
    {
        GameObject selected = GetRandomTourist();

        bool fromRight = Random.value > 0.5f;
        float randomY = Random.Range(minY, maxY);

        Vector2 spawnPos;
        GameObject t = Instantiate(selected);

        Tourist tourist = t.GetComponent<Tourist>();

        // 🔥 AUMENTAR VELOCIDAD SEGÚN RONDA
        int round = GameManager.Instance.currentRound;
        tourist.speed += round * 0.5f;

        if (fromRight)
        {
            spawnPos = new Vector2(rightX, randomY);
            tourist.direction = -1;
        }
        else
        {
            spawnPos = new Vector2(leftX, randomY);
            tourist.direction = 1;
        }

        t.transform.position = spawnPos;
    }

    GameObject GetRandomTourist()
    {
        float r = Random.value;

        if (r < 0.35f)
            return dominicano;
        else if (r < 0.65f)
            return normal;
        else if (r < 0.85f)
            return gringo;
        else if (r < 0.95f)
            return politur;
        else
            return crucerista;
    }
}