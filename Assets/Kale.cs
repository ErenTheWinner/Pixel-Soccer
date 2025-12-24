using UnityEngine;

public class Kale : MonoBehaviour
{
    public bool solKaleMi; // Inspector'dan işaretleyeceğiz
    public GameManager yonetici; // Yöneticiye haber vermek için

    void OnTriggerEnter2D(Collider2D other)
    {
        // Çarpan şeyin adı "Ball" ise
        if (other.name == "Ball")
        {
            yonetici.GolOldu(solKaleMi);
        }
    }
}
