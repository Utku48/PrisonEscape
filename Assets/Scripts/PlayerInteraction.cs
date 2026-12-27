using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerInteraction : MonoBehaviour
{
    public Transform guiltyGreen;
    public GuardianController gardiyan;
    public ExitDoorController disKapi;
    public GameplayUI arayuz;
    public ParticleSystem kazanmaEfekti;
    public ParticleSystem hizEfekti;
    [Min(0.1f)] public float gucluHiz = 9f;
    [Min(0.1f)] public float hizSuresi = 5f;
    [Min(0.1f)] public float etkilesimMesafesi = 2f;

    private enum HizDurumu { Alinmadi, Hazir, Aktif, Kullanildi }
    private enum Secim { Yok, Guclendirme, Anahtar, Kapi }

    private PlayerController oyuncu;
    private HizDurumu durum;
    private float normalHiz;
    private float kalanSure;

    void Awake()
    {
        oyuncu = GetComponent<PlayerController>();
    }

    void LateUpdate()
    {
        if (!oyuncu.enabled) return;
        HiziGuncelle();
        EtkilesimiGuncelle();
    }

    void GuclendirmeAl()
    {
        durum = HizDurumu.Hazir;
        kazanmaEfekti.Play();
        arayuz.HizHazir();
        arayuz.Bildir("Hız güçlendirmesi kazanıldı!", "Kullanmak için SHIFT tuşuna bas");
    }

    void HiziGuncelle()
    {
        if (durum == HizDurumu.Hazir && Input.GetKeyDown(KeyCode.LeftShift))
        {
            durum = HizDurumu.Aktif;
            normalHiz = oyuncu.hareketHizi;
            oyuncu.hareketHizi = gucluHiz;
            kalanSure = hizSuresi;
            hizEfekti.Play();
            arayuz.HizBaslat();
            arayuz.Bildir("Hız güçlendirmesi kullanıldı!");
        }
        else if (durum == HizDurumu.Aktif)
        {
            kalanSure -= Time.deltaTime;
            arayuz.hizCubugu.fillAmount = Mathf.Clamp01(kalanSure / hizSuresi);
            if (kalanSure <= 0f) HiziBitir();
        }
    }

    void HiziBitir()
    {
        oyuncu.hareketHizi = normalHiz;
        durum = HizDurumu.Kullanildi;
        hizEfekti.Stop();
        arayuz.hizPaneli.SetActive(false);
    }

    void OnDisable()
    {
        if (durum == HizDurumu.Aktif) HiziBitir();
    }

    void EtkilesimiGuncelle()
    {
        Vector3 konum = transform.position;
        Secim secim = Secim.Yok;
        float enYakin = float.PositiveInfinity;
        float mesafe = Vector3.Distance(konum, guiltyGreen.position);
        // Yeşil mahkûm güçlendirmeyi kendi hücresinin parmaklıklarından verir.
        if (durum == HizDurumu.Alinmadi && mesafe <= etkilesimMesafesi)
        {
            secim = Secim.Guclendirme;
            enYakin = mesafe;
        }

        mesafe = Vector3.Distance(konum, gardiyan.transform.position);
        if (!oyuncu.exitKey && mesafe < enYakin && gardiyan.AnahtarCalinabilir())
        {
            secim = Secim.Anahtar;
            enYakin = mesafe;
        }

        mesafe = disKapi.Uzaklik(konum);
        if (!disKapi.Acildi && mesafe < enYakin && mesafe <= etkilesimMesafesi)
            secim = Secim.Kapi;

        string ipucu = null;
        switch (secim)
        {
            case Secim.Guclendirme:
                if (Input.GetKeyDown(KeyCode.E)) GuclendirmeAl();
                else ipucu = "E - Güçlendirme Al";
                break;

            case Secim.Anahtar:
                if (Input.GetKeyDown(KeyCode.X))
                {
                    oyuncu.exitKey = true;
                    arayuz.anahtarPaneli.SetActive(true);
                    arayuz.Bildir("Dış kapının anahtarı çalındı!");
                }
                else ipucu = "X - Anahtarı Çal";
                break;

            case Secim.Kapi:
                if (!oyuncu.exitKey)
                    ipucu = "Dış kapı kilitli. Gardiyanın anahtarını bulmalısın.";
                else if (Input.GetKeyDown(KeyCode.E))
                {
                    disKapi.Ac(oyuncu);
                    arayuz.Bildir("Dış kapı açıldı!");
                }
                else ipucu = "E - Dış Kapıyı Aç";
                break;
        }
        arayuz.IpucuGoster(ipucu);
    }
}
