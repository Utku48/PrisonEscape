using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    public float hareketHizi = 5f;
    public float donusHizi = 10f;
    public Transform kameraTransformu;

    private Rigidbody fizikGovdesi;
    private Vector2 hareketGirdisi;

    public bool key = false;
    public bool exitKey = false;

    void Awake()
    {
        fizikGovdesi = GetComponent<Rigidbody>();

        if (kameraTransformu == null && Camera.main != null)
            kameraTransformu = Camera.main.transform;
    }

    void Update()
    {
        hareketGirdisi.x = Input.GetAxisRaw("Horizontal");
        hareketGirdisi.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        if (kameraTransformu == null)
            return;

        Vector3 ileri = kameraTransformu.forward;
        Vector3 sag = kameraTransformu.right;
        ileri.y = 0f;
        sag.y = 0f;
        ileri.Normalize();
        sag.Normalize();

        Vector3 hareketYonu = ileri * hareketGirdisi.y + sag * hareketGirdisi.x;
        hareketYonu = Vector3.ClampMagnitude(hareketYonu, 1f);

        // Dikey hiz yer cekimine birakilir.
        fizikGovdesi.velocity = new Vector3(
            hareketYonu.x * hareketHizi,
            fizikGovdesi.velocity.y,
            hareketYonu.z * hareketHizi);

        if (hareketYonu.sqrMagnitude > 0.001f)
        {
            Quaternion hedefDonus = Quaternion.LookRotation(hareketYonu);
            fizikGovdesi.MoveRotation(Quaternion.Slerp(
                fizikGovdesi.rotation,
                hedefDonus,
                donusHizi * Time.fixedDeltaTime));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Key"))
        {
            key = true;
            Destroy(other.gameObject);
        }
    }

}