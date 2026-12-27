using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public PlayerController oyuncu;
    public CameraController kamera;
    public CanvasGroup ekran;
    public TMP_Text baslik;
    public Button tekrarDene;

    public TMP_Text aciklama;
    public GameplayUI arayuz;
    public bool Bitti { get; private set; }

    void Awake()
    {
        ekran.gameObject.SetActive(false);
        tekrarDene.onClick.AddListener(TekrarDene);
    }

    public void Yakalandin(string neden = "Gardiyan seni yakaladı!")
    {
        if (Bitti) return;
        Bitti = true;
        aciklama.text = neden;
        arayuz.gameObject.SetActive(false);
        oyuncu.GetComponent<PlayerInteraction>().enabled = false;

        oyuncu.enabled = false;
        Rigidbody govde = oyuncu.GetComponent<Rigidbody>();
        govde.velocity = Vector3.zero;
        govde.angularVelocity = Vector3.zero;
        govde.isKinematic = true;
        kamera.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ekran.alpha = 0.8f;
        baslik.transform.localScale = Vector3.one * 0.9f;
        ekran.gameObject.SetActive(true);
        DOTween.Sequence()
            .Append(ekran.DOFade(1f, 0.12f))
            .Join(baslik.transform.DOScale(1f, 0.38f).SetEase(Ease.OutBack))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void TekrarDene()
    {
        tekrarDene.interactable = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
