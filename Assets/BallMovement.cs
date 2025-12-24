using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float hizCarpani = 1.01f; // Her çarpışmada %2 hızlanır
    public AudioClip sesDosyasi; // Sesi buraya sürükleyeceğiz
    public AudioSource hoparlor; // Hoparlörü buraya tanıtacağız
    public float startSpeed = 3f; // Başlangıç hızı
    public Rigidbody2D rb; // Topun motoruna (fiziğine) erişmek için

    void Start()
    {
        // Oyun başladığında topu fırlat
        Launch();
    }

    void Launch()
    {
        // X yönü: Rastgele -1 (Sol) ya da 1 (Sağ) seç
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        
        // Y yönü: Rastgele -1 (Aşağı) ya da 1 (Yukarı) seç
        float y = Random.Range(0, 2) == 0 ? -1 : 1;

        // Topun hızını (Velocity) ayarlıyoruz
        rb.linearVelocity = new Vector2(startSpeed * x, startSpeed * y);

        // Topa rastgele bir dönme kuvveti (Angular Velocity) ver
        // -360 ile 360 arasında rastgele bir hızda dönecek.
        rb.angularVelocity = Random.Range(-360f, 360f);
    }
    // Bu fonksiyonu GameManager çağıracak
    
    public void ResetTop()
    {
        // Topu tam merkeze ışınla
        transform.position = Vector2.zero; 
        // Tekrar fırlat
        Launch();
    }

    // Top bir şeye çarptığında (On Collision) çalışır
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Ses her zaman çalsın (Duvara çarpınca da "bip" desin)
        hoparlor.PlayOneShot(sesDosyasi);

        // KİMLİK KONTROLÜ:
        // Çarptığım şeyin adı "Player" VEYA (||) "Enemy" ise hızlan
        if (collision.gameObject.name == "Player" || collision.gameObject.name == "Enemy")
        {
            rb.linearVelocity = rb.linearVelocity * hizCarpani;
            
            // Console penceresinden hızlandığını takip etmek istersen:
            Debug.Log("Hızlandı! Yeni Hız: " + rb.linearVelocity.magnitude);
        }
    }
}
