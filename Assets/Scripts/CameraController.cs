using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public Transform kameraHedefi;
    public float kameraMesafesi = 4f;
    public float kameraYuksekligi = 2f;
    public float mouseHassasiyeti = 3f;
    public float takipYumusatmaSuresi = 0.08f;
    public float minimumDikeyAci = -15f;
    public float maksimumDikeyAci = 60f;

    public LayerMask engelKatmanlari;
    public float carpismaYaricapi = 0.25f;
    public float duvarPayi = 0.08f;

    private float yatayAci;
    private float dikeyAci;
    private Vector3 takipHizi;

    void Start()
    {
        if (kameraHedefi == null)
        {
            Debug.LogWarning("CameraTarget referansi atanmamis.", this);
            enabled = false;
            return;
        }

        yatayAci = transform.eulerAngles.y;
        dikeyAci = Mathf.Clamp(
            Mathf.Atan2(kameraYuksekligi, kameraMesafesi) * Mathf.Rad2Deg,
            minimumDikeyAci, maksimumDikeyAci);

        // Player ve CameraTarget ayni katmanda bulunur.
        engelKatmanlari &= ~(1 << kameraHedefi.gameObject.layer);
        ImleciKilitle();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            ImleciKilitle();
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        yatayAci += Input.GetAxis("Mouse X") * mouseHassasiyeti;
        dikeyAci -= Input.GetAxis("Mouse Y") * mouseHassasiyeti;
        dikeyAci = Mathf.Clamp(dikeyAci, minimumDikeyAci, maksimumDikeyAci);
    }

    void LateUpdate()
    {
        if (kameraHedefi == null)
            return;

        Quaternion donus = Quaternion.Euler(dikeyAci, yatayAci, 0f);
        float yorungeMesafesi = new Vector2(kameraMesafesi, kameraYuksekligi).magnitude;
        Vector3 istenenKonum = kameraHedefi.position
            - donus * Vector3.forward * yorungeMesafesi;

        Vector3 hedefKonum = KameraCarpismasiniDuzelt(istenenKonum);
        Vector3 yumusakKonum = Vector3.SmoothDamp(
            transform.position, hedefKonum, ref takipHizi,
            Mathf.Max(0.01f, takipYumusatmaSuresi));

        // Yumusatma da kose veya duvarin arkasina tasmasin.
        Vector3 guvenliKonum = KameraCarpismasiniDuzelt(yumusakKonum);
        if ((guvenliKonum - yumusakKonum).sqrMagnitude > 0.0001f)
            takipHizi = Vector3.zero;

        transform.position = guvenliKonum;
        Vector3 bakisYonu = kameraHedefi.position - transform.position;
        if (bakisYonu.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(bakisYonu);
    }

    private Vector3 KameraCarpismasiniDuzelt(Vector3 konum)
    {
        Vector3 yon = konum - kameraHedefi.position;
        float mesafe = yon.magnitude;
        if (mesafe < 0.001f)
            return konum;

        RaycastHit carpma;
        if (Physics.SphereCast(kameraHedefi.position, carpismaYaricapi,
            yon / mesafe, out carpma, mesafe, engelKatmanlari,
            QueryTriggerInteraction.Ignore))
        {
            return kameraHedefi.position + yon / mesafe
                * Mathf.Max(0f, carpma.distance - duvarPayi);
        }

        return konum;
    }

    private void ImleciKilitle()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
