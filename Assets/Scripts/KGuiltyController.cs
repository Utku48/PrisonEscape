using UnityEngine;

public class KGuiltyController : MonoBehaviour
{
    public Transform noktaA;
    public Transform noktaB;
    public Transform oyuncu;
    public GameOverManager oyunSonu;
    public MeshFilter gorusAlani;
    public Collider[] parmakliklar;
    public LayerMask engeller;
    public float hiz = 1.5f;
    public float donusHizi = 260f;
    public float gorusMesafesi = 4f;
    [Range(1, 180)] public float gorusAcisi = 70f;

    private Transform hedef;
    private float bekleme;
    private DetectionZone alan;

    void Start()
    {
        hedef = noktaB;
        alan = new DetectionZone(transform, gorusAlani, engeller, parmakliklar);
    }

    void Update()
    {
        if (oyunSonu.Bitti) return;
        VoltaAt();
        alan.Ciz(gorusAcisi, gorusMesafesi, 0.25f);

        Vector3 fark = oyuncu.position - transform.position;
        fark.y = 0f;
        float uzaklik = fark.magnitude;
        if (uzaklik <= gorusMesafesi && Vector3.Angle(transform.forward, fark) <= gorusAcisi / 2f
            && alan.AcikMesafe(fark.normalized, uzaklik) >= uzaklik)
            oyunSonu.Yakalandin("Kırmızı mahkûm seni gardiyanlara şikâyet etti!");
    }

    void VoltaAt()
    {
        if (bekleme > 0f)
        {
            bekleme -= Time.deltaTime;
            return;
        }

        Vector3 yon = hedef.position - transform.position;
        if (yon.sqrMagnitude < 0.001f)
        {
            hedef = hedef == noktaA ? noktaB : noktaA;
            bekleme = 0.65f;
            return;
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation,
            Quaternion.LookRotation(yon), donusHizi * Time.deltaTime);
        if (Vector3.Dot(transform.forward, yon.normalized) > 0.98f)
            transform.position = Vector3.MoveTowards(transform.position, hedef.position, hiz * Time.deltaTime);
    }

    void OnDestroy()
    {
        alan?.Temizle();
    }
}
