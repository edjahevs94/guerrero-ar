using UnityEngine;

// Trae el dado a la mano del jugador (lo llama el gesto de pulgar arriba).
[RequireComponent(typeof(Rigidbody))]
public class DiceReturn : MonoBehaviour
{
    [Tooltip("La mano a la que vuelve el dado (RightHandAnchor del Camera Rig)")]
    public Transform mano;

    [Tooltip("Altura en metros sobre la mano donde aparece el dado")]
    public float alturaSobreMano = 0.12f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void TraerALaMano()
    {
        if (mano == null)
        {
            Debug.LogWarning("DiceReturn: falta asignar la mano en el Inspector");
            return;
        }

        Vector3 destino = mano.position + Vector3.up * alturaSobreMano;

        // Quitar la velocidad para que no salga disparado (solo si tiene física activa)
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.position = destino;
        transform.position = destino;

        Debug.Log("Dado traído a la mano");
    }
}