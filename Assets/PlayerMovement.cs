using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;

    void Update()
    {
        // --- HAREKET GİRİŞLERİ ---
        
        // Dikey Hareket (W - S)
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector2.up * moveSpeed * Time.deltaTime, Space.World);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector2.down * moveSpeed * Time.deltaTime, Space.World);
        }

        // Yatay Hareket (A - D) -> YENİ EKLENDİ
        if (Input.GetKey(KeyCode.D)) // Sağa git (Orta sahaya doğru)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime, Space.World);
        }
        else if (Input.GetKey(KeyCode.A)) // Sola git (Kaleye doğru)
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime, Space.World);
        }

        // --- SINIRLANDIRMA (KELEPÇE / CLAMP) ---

        // Y Ekseni (Yukarı Aşağı Sınırı) - Eskisi gibi
        float yPozisyonu = Mathf.Clamp(transform.position.y, -3.8f, 3.8f);

        // X Ekseni (İleri Geri Sınırı) - YENİ!
        // Oyuncu -8 (Kale önü) ile -0.5 (Orta saha çizgisi) arasında gezebilir.
        // Kendi sahnene göre bu sayıları değiştirebilirsin.
        float xPozisyonu = Mathf.Clamp(transform.position.x, -8.0f, -0.5f);

        // Pozisyonu güncelle
        transform.position = new Vector2(xPozisyonu, yPozisyonu);


        // --- ANİMASYON (EĞİLME) ---
        // Sadece yukarı aşağı giderken eğilsin, sağa sola giderken değil.
        if (Input.GetKey(KeyCode.W))
            transform.rotation = Quaternion.Euler(0, 0, 15);
        else if (Input.GetKey(KeyCode.S))
            transform.rotation = Quaternion.Euler(0, 0, -15);
        else
            transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}