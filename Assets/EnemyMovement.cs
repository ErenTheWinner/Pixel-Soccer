using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 8f;

    void Update()
    {
        // --- HAREKET GİRİŞLERİ ---

        // Dikey (Yukarı - Aşağı Ok)
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(Vector2.up * moveSpeed * Time.deltaTime, Space.World);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(Vector2.down * moveSpeed * Time.deltaTime, Space.World);
        }

        // Yatay (Sağ - Sol Ok) -> YENİ
        if (Input.GetKey(KeyCode.LeftArrow)) // Sola git (Orta sahaya doğru)
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime, Space.World);
        }
        else if (Input.GetKey(KeyCode.RightArrow)) // Sağa git (Kaleye doğru)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime, Space.World);
        }

        // --- SINIRLANDIRMA (CLAMP) ---

        float yPozisyonu = Mathf.Clamp(transform.position.y, -3.8f, 3.8f);

        // X Ekseni Sınırı - YENİ!
        // Rakip 0.5 (Orta saha) ile 8.0 (Kendi kalesi) arasında gezebilir.
        float xPozisyonu = Mathf.Clamp(transform.position.x, 0.5f, 8.0f);

        transform.position = new Vector2(xPozisyonu, yPozisyonu);

        // --- ANİMASYON ---
        if (Input.GetKey(KeyCode.UpArrow))
            transform.rotation = Quaternion.Euler(0, 0, 15);
        else if (Input.GetKey(KeyCode.DownArrow))
            transform.rotation = Quaternion.Euler(0, 0, -15);
        else
            transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}