using UnityEngine;
using UnityEngine.UI; // Resimler için
using TMPro; // Yazılar için (Kazanan yazısı)
using UnityEngine.SceneManagement; // Menüye dönmek için

public class GameManager : MonoBehaviour
{
    [Header("Skor Resim Kutuları")]
    public Image solSkorResmi;
    public Image sagSkorResmi;

    [Header("Görseller ve Paneller")]
    public Sprite[] sayiResimleri; // 0-9 arası resimler
    public GameObject oyunBittiPaneli; // Siyah ekran
    public TextMeshProUGUI kazananYazisi; // Kim kazandı yazısı

    int solPuan = 0;
    int sagPuan = 0;
    int hedefSkor = 5; // Varsayılan 5

    public BallMovement topScripti;

    void Start()
    {
        // 1. Menüden gelen hedef puanı al
        hedefSkor = PlayerPrefs.GetInt("HedefSkor", 5);
        
        // 2. Paneli başlangıçta gizle (Eğer atanmışsa)
        if (oyunBittiPaneli != null)
        {
            oyunBittiPaneli.SetActive(false);
        }
    }

    public void GolOldu(bool solKaleMi)
    {
        if (solKaleMi)
        {
            sagPuan++; // Sağ taraf gol attı
            
            // Görseli güncelle (9'u geçerse hata vermesin diye sınırla)
            int gosterilecekPuan = (sagPuan > 9) ? 9 : sagPuan;
            sagSkorResmi.sprite = sayiResimleri[gosterilecekPuan];
        }
        else
        {
            solPuan++; // Sol taraf gol attı

            // Görseli güncelle
            int gosterilecekPuan = (solPuan > 9) ? 9 : solPuan;
            solSkorResmi.sprite = sayiResimleri[gosterilecekPuan];
        }

        // --- KRİTİK NOKTA: KAZANAN VAR MI? ---
        if (sagPuan >= hedefSkor)
        {
            OyunBitti("SAĞ TAKIM KAZANDI!");
        }
        else if (solPuan >= hedefSkor)
        {
            OyunBitti("SOL TAKIM KAZANDI!");
        }
        else
        {
            // Oyun bitmediyse topu resetle ve devam et
            topScripti.ResetTop();
        }
    }

    void OyunBitti(string mesaj)
    {
        // Paneli aç
        if (oyunBittiPaneli != null)
        {
            oyunBittiPaneli.SetActive(true);
            
            // Kazananı yaz
            if (kazananYazisi != null)
            {
                kazananYazisi.text = mesaj;
            }
            
            // Topu yok et ki oyun dursun
            topScripti.gameObject.SetActive(false);
        }
    }

    public void MenuyeDon()
    {
        SceneManager.LoadScene("Menu");
    }
}