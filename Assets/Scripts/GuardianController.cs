using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardianController : MonoBehaviour
{
    public enum Durum { Patrol, Chase }
    public Durum MevcutDurum { get; private set; } = Durum.Patrol;

    [Header("Sahne")]
    public Transform noktaA;
    public Transform noktaB;
    public Transform oyuncu;
    public GameOverManager oyunSonu;
    public MeshFilter gorusAlani;
    public LayerMask engeller;

    [Header("Hareket")]
    [Min(0)] public float devriyeHizi = 2f;
    [Min(0)] public float kovalamaHizi = 5.75f;
    [Min(0)] public float donusHizi = 5f;
    [Min(0)] public float beklemeSuresi = 1f;

    [Header("Algılama")]
    [Min(0.1f)] public float gorusMesafesi = 12f;
    [Range(1, 180)] public float gorusAcisi = 100f;
    [Tooltip("Açıksa oyuncu görülür görülmez yakalanır. Kapalıysa önce kovalama başlar.")]
    public bool anindaYakala = false;
    [Min(0)] public float algilamaSuresi = 2f;
    [Range(0, 1)] public float saydamlik = 0.25f;
    [Min(0)] public float yakalamaMesafesi = 1.2f;

    private NavMeshAgent ajan;
    private Transform hedef;
    private float bekleme;
    private float gorulme;
    private float sonrakiTakip;
    private bool yakalandi;

    [Header("Anahtar çalma")]
    public Transform anahtarBolgesi;
    [Min(0.1f)] public float calmaMesafesi = 1.8f;

    private DetectionZone alan;

    void Start()
    {
        ajan = GetComponent<NavMeshAgent>();
        ajan.updateRotation = false;
        ajan.isStopped = false;
        ajan.speed = devriyeHizi;
        hedef = noktaA;
        ajan.SetDestination(hedef.position);
        alan = new DetectionZone(transform, gorusAlani, engeller);
    }

    void Update()
    {
        if (yakalandi) return;
        if (oyunSonu.Bitti)
        {
            ajan.isStopped = true;
            return;
        }

        Vector3 fark = oyuncu.position - transform.position;
        fark.y = 0f;

        if (MevcutDurum == Durum.Patrol)
        {
            bool gorunuyor = fark.magnitude <= gorusMesafesi
                && Vector3.Angle(transform.forward, fark) <= gorusAcisi / 2f
                && YolAcik(fark);

            // Algılama tamamlanmadan oyuncunun yanından geçme.
            if (ajan.isStopped != gorunuyor)
                ajan.isStopped = gorunuyor;

            if (!gorunuyor)
                DevriyeGez();

            if (gorunuyor && anindaYakala)
            {
                Debug.Log("Oyuncu fark edildi!");
                OyuncuyuYakala();
                return;
            }

            gorulme = gorunuyor ? gorulme + Time.deltaTime : 0f;
            if (gorunuyor && gorulme >= algilamaSuresi)
            {
                MevcutDurum = Durum.Chase;
                ajan.isStopped = false;
                ajan.speed = kovalamaHizi;
                sonrakiTakip = 0f;
                Debug.Log("Oyuncu fark edildi!");
            }
        }

        if (MevcutDurum == Durum.Chase)
        {
            if (fark.magnitude <= yakalamaMesafesi && YolAcik(fark))
            {
                OyuncuyuYakala();
                return;
            }

            // Kapı hareket ederken de rotayı düzenli olarak güncelle.
            if (Time.time >= sonrakiTakip)
            {
                sonrakiTakip = Time.time + 0.1f;
                Vector3 ayak = oyuncu.position - Vector3.up * ajan.baseOffset;
                if (NavMesh.SamplePosition(ayak, out NavMeshHit hedefNokta, 0.8f, ajan.areaMask))
                    ajan.SetDestination(hedefNokta.position);
            }
        }

        Vector3 yon = ajan.isStopped ? fark : ajan.desiredVelocity;
        yon.y = 0f;
        if (yon.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(yon), donusHizi * Time.deltaTime);
    }

    void OyuncuyuYakala()
    {
        yakalandi = true;
        ajan.isStopped = true;
        ajan.ResetPath();
        ajan.velocity = Vector3.zero;
        oyunSonu.Yakalandin();
    }

    void DevriyeGez()
    {
        if (ajan.pathPending || ajan.remainingDistance > ajan.stoppingDistance + 0.05f)
            return;

        bekleme += Time.deltaTime;
        if (bekleme < beklemeSuresi) return;

        bekleme = 0f;
        hedef = hedef == noktaA ? noktaB : noktaA;
        ajan.SetDestination(hedef.position);
    }

    bool YolAcik(Vector3 fark)
    {
        return !Physics.Raycast(transform.position, fark.normalized, fark.magnitude,
            engeller, QueryTriggerInteraction.Ignore);
    }

    public bool AnahtarCalinabilir()
    {
        if (MevcutDurum != Durum.Patrol || gorulme > 0f || oyunSonu.Bitti) return false;

        Vector3 fark = oyuncu.position - transform.position;
        fark.y = 0f;
        Vector3 arka = anahtarBolgesi.position - transform.position;
        return fark.magnitude <= calmaMesafesi
            && Vector3.Dot(arka.normalized, fark.normalized) > 0.5f
            && YolAcik(fark);
    }

    void LateUpdate()
    {
        if (oyunSonu.Bitti) return;
        float oran = Mathf.Clamp01(gorulme / Mathf.Max(0.01f, algilamaSuresi));
        alan.Ciz(gorusAcisi, gorusMesafesi, saydamlik + oran * 0.18f);
    }

    void OnDestroy()
    {
        alan?.Temizle();
    }
}
