using UnityEngine;

public class Tourist : MonoBehaviour
{
    public float speed = 2f;
    public int direction = -1;

    public int moneyValue = 100;

    public AudioClip hitSound;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        float scale = 0.5f;
        float flip = direction == -1 ? -1 : 1;

        transform.localScale = new Vector3(scale * flip, scale, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coco"))
        {
            // 🔊 SONIDO (DESDE LA CÁMARA)
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddMoney(moneyValue);

                if (moneyValue == 200) // gringo
                {
                    GameManager.Instance.AddCoco(1);
                }
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}