using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // TextMeshPro kutusunu okumak için gerekli!

public class MenuManager : MonoBehaviour
{
    public TMP_InputField hedefPuanKutusu; // Kutuya buradan ulaşacağız

    public void OyunuBaslat()
    {
        // 1. Kutudaki yazıyı al
        string girilenDeger = hedefPuanKutusu.text;

        // 2. Eğer boşsa varsayılan olarak 5 yap, değilse girilen sayıyı al
        int hedefPuan = 5;
        if (girilenDeger != "")
        {
            hedefPuan = int.Parse(girilenDeger);
        }

        // 3. POSTACIYA VER (PlayerPrefs)
        // "HedefSkor" adıyla kaydediyoruz, oyun sahnesinde bu adla çağıracağız.
        PlayerPrefs.SetInt("HedefSkor", hedefPuan);

        // 4. Sahneyi Yükle
        SceneManager.LoadScene("SampleScene"); 
    }

    public void OyundanCik()
    {
        Application.Quit();
    }
}