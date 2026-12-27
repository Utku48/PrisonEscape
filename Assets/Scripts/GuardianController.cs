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
    [Min(0)] public float kovalamaHizi = 4.5f;
    [Min(0)] public float donusHizi = 5f;
    [Min(0)] public float beklemeSuresi = 1f;

    [Header("Algılama")]
    [Min(0.1f)] public float gorusMesafesi = 5f;
    [Range(1, 180)] public float gorusAcisi = 70f;
    [Tooltip("Açıksa oyuncu görülür görülmez yakalanır. Kapalıysa önce kovalama başlar.")]
    public bool anindaYakala = true;
    [Min(0)] public float algilamaSuresi = 2f;
    [Range(0, 1)] public float saydamlik = 0.25f;
    [Min(0)] public float yakalamaMesafesi = 1.2f;

    private NavMeshAgent ajan;
    private Transform hedef;
    private float bekleme;
    private float gorulme;
    private float sonrakiTakip;
    private bool yakalandi;

    private const int Dilim = 36;
    private readonly Vector3[] koseler = new Vector3[Dilim + 2];
    private Mesh yelpaze;
    private Material renk;

    void Start()
    {
        ajan = GetComponent<NavMeshAgent>();
        ajan.updateRotation = false;
        ajan.speed = devriyeHizi;
        hedef = noktaA;
        ajan.SetDestination(hedef.position);
        GorusAlaniOlustur();
    }

    void Update()
    {
        if (yakalandi) return;

        Vector3 yon = ajan.desiredVelocity;
        yon.y = 0f;
        if (yon.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(yon), donusHizi * Time.deltaTime);

        Vector3 fark = oyuncu.position - transform.position;
        fark.y = 0f;

        if (MevcutDurum == Durum.Patrol)
        {
            DevriyeGez();
            bool gorunuyor = fark.magnitude <= gorusMesafesi
                && Vector3.Angle(transform.forward, fark) <= gorusAcisi / 2f
                && YolAcik(fark);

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
                ajan.speed = kovalamaHizi;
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
                ajan.SetDestination(oyuncu.position - Vector3.up * ajan.baseOffset);
            }
        }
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

    void GorusAlaniOlustur()
    {
        yelpaze = new Mesh { name = "DetectionZone" };
        yelpaze.MarkDynamic();
        yelpaze.vertices = koseler;
        int[] ucgenler = new int[Dilim * 3];
        for (int i = 0; i < Dilim; i++)
        {
            ucgenler[3 * i] = 0;
            ucgenler[3 * i + 1] = i + 1;
            ucgenler[3 * i + 2] = i + 2;
        }
        yelpaze.triangles = ucgenler;
        gorusAlani.sharedMesh = yelpaze;
        renk = gorusAlani.GetComponent<MeshRenderer>().material;
    }

    void LateUpdate()
    {
        if (yakalandi) return;

        // Algılama ile aynı yükseklikten bakarak yelpazeyi duvarlarda kes.
        for (int i = 0; i <= Dilim; i++)
        {
            float aci = gorusAcisi * ((float)i / Dilim - 0.5f);
            Vector3 yon = Quaternion.Euler(0f, aci, 0f) * Vector3.forward;
            bool engelVar = Physics.Raycast(transform.position, transform.TransformDirection(yon),
                out RaycastHit temas, gorusMesafesi, engeller, QueryTriggerInteraction.Ignore);
            koseler[i + 1] = yon * (engelVar ? temas.distance : gorusMesafesi);
        }
        yelpaze.vertices = koseler;
        yelpaze.RecalculateBounds();
        float oran = Mathf.Clamp01(gorulme / Mathf.Max(0.01f, algilamaSuresi));
        renk.color = new Color(1f, 0.045f, 0.035f, Mathf.Clamp01(saydamlik + oran * 0.18f));
    }

    void OnDestroy()
    {
        Destroy(yelpaze);
        Destroy(renk);
    }
}
