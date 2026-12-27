using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    public GameObject ipucuPaneli;
    public TMP_Text ipucu;
    public CanvasGroup bildirim;
    public TMP_Text mesaj;
    public TMP_Text altMesaj;
    public GameObject anahtarPaneli;
    public GameObject hizPaneli;
    public TMP_Text hizYazisi;
    public Image hizCubugu;

    private Sequence animasyon;
    private string sonIpucu;

    public void IpucuGoster(string yazi)
    {
        if (sonIpucu == yazi) return;
        sonIpucu = yazi;
        ipucuPaneli.SetActive(yazi != null);
        if (yazi == null) return;

        ipucu.text = yazi;
        float genislik = Mathf.Clamp(ipucu.GetPreferredValues(yazi).x + 52f, 270f, 760f);
        ipucuPaneli.GetComponent<RectTransform>().sizeDelta = new Vector2(genislik, 62f);
        ipucu.rectTransform.sizeDelta = new Vector2(genislik - 40f, 54f);
    }

    public void Bildir(string yazi, string alt = "")
    {
        animasyon?.Kill();
        mesaj.text = yazi;
        altMesaj.text = alt;
        mesaj.rectTransform.anchoredPosition = new Vector2(0, alt.Length > 0 ? 16f : 0f);
        bildirim.alpha = 0f;
        animasyon = DOTween.Sequence()
            .Append(bildirim.DOFade(1f, 0.15f))
            .AppendInterval(2.6f)
            .Append(bildirim.DOFade(0f, 0.25f))
            .SetLink(gameObject);
    }

    public void HizHazir()
    {
        hizPaneli.SetActive(true);
        hizYazisi.text = "SHIFT - Hız Güçlendirmesi";
        hizCubugu.transform.parent.gameObject.SetActive(false);
    }

    public void HizBaslat()
    {
        hizYazisi.text = "Hız Güçlendirmesi";
        hizYazisi.rectTransform.anchoredPosition = new Vector2(0f, 9f);
        hizCubugu.fillAmount = 1f;
        hizCubugu.transform.parent.gameObject.SetActive(true);
    }
}
