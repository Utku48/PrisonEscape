using DG.Tweening;
using UnityEngine;

public class ExitDoorController : MonoBehaviour
{
    public Transform solKanat;
    public Transform sagKanat;
    public Renderer[] boyanacakParcalar;
    public float kaymaMesafesi = 1.78f;
    public float acilmaSuresi = 1.5f;
    public bool Acildi { get; private set; }

    private Material kapiRengi;

    public float Uzaklik(Vector3 konum)
    {
        Vector3 yerel = transform.InverseTransformPoint(konum);
        float kenar = Mathf.Max(0f, Mathf.Abs(yerel.x) - 1.5f);
        return new Vector2(kenar, yerel.z).magnitude;
    }

    public void Ac(PlayerController oyuncu)
    {
        if (Acildi || !oyuncu.exitKey) return;
        Acildi = true;

        // Sadece bu kapının kanatları ve üst şeridi renk değiştirir.
        kapiRengi = new Material(boyanacakParcalar[0].sharedMaterial);
        foreach (Renderer parca in boyanacakParcalar)
            parca.sharedMaterial = kapiRengi;

        DOTween.Sequence()
            .Append(solKanat.DOLocalMoveX(solKanat.localPosition.x - kaymaMesafesi, acilmaSuresi))
            .Join(sagKanat.DOLocalMoveX(sagKanat.localPosition.x + kaymaMesafesi, acilmaSuresi))
            .Join(kapiRengi.DOColor(new Color(0.12f, 0.88f, 0.38f), acilmaSuresi))
            .SetLink(gameObject);
    }

    void OnDestroy()
    {
        if (kapiRengi != null) Destroy(kapiRengi);
    }
}
