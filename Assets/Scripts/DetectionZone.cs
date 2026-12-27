using UnityEngine;

// İki karakter de aynı yelpazeyi kullanır. Mesh bir kez oluşturulur.
public class DetectionZone
{
    private const int Dilim = 48;
    private readonly Vector3[] koseler = new Vector3[Dilim + 2];
    private readonly Mesh yelpaze;
    private readonly Material renk;
    private readonly Transform karakter;
    private readonly LayerMask engeller;
    private readonly Collider[] parmakliklar;
    private readonly RaycastHit[] temaslar;

    public DetectionZone(Transform karakter, MeshFilter gorusAlani, LayerMask engeller,
        Collider[] parmakliklar = null)
    {
        this.karakter = karakter;
        this.engeller = engeller;
        this.parmakliklar = parmakliklar;
        if (parmakliklar != null) temaslar = new RaycastHit[16];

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

    public float AcikMesafe(Vector3 yon, float mesafe)
    {
        if (parmakliklar == null)
        {
            bool carpti = Physics.Raycast(karakter.position, yon, out RaycastHit temas,
                mesafe, engeller, QueryTriggerInteraction.Ignore);
            return carpti ? temas.distance : mesafe;
        }

        // Yalnızca kırmızı mahkûmun kendi hücresindeki parmaklıkları atla.
        int adet = Physics.RaycastNonAlloc(karakter.position, yon, temaslar,
            mesafe, engeller, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < adet; i++)
        {
            if (System.Array.IndexOf(parmakliklar, temaslar[i].collider) < 0)
                mesafe = Mathf.Min(mesafe, temaslar[i].distance);
        }
        return mesafe;
    }

    public void Ciz(float aci, float mesafe, float alfa)
    {
        for (int i = 0; i <= Dilim; i++)
        {
            float derece = aci * ((float)i / Dilim - 0.5f);
            Vector3 yon = Quaternion.Euler(0f, derece, 0f) * Vector3.forward;
            koseler[i + 1] = yon * AcikMesafe(karakter.TransformDirection(yon), mesafe);
        }
        yelpaze.vertices = koseler;
        yelpaze.RecalculateBounds();
        renk.color = new Color(1f, 0.045f, 0.035f, Mathf.Clamp01(alfa));
    }

    public void Temizle()
    {
        Object.Destroy(yelpaze);
        Object.Destroy(renk);
    }
}
