using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

// Vida compartida por el guerrero y los esqueletos.
public class Vida : MonoBehaviour
{
    public int vidaMaxima = 10;

    [Header("Al morir")]
    [Tooltip("Componentes que se desactivan al morir (ej. WarriorController o SkeletonAI)")]
    public Behaviour[] desactivarAlMorir;
    [Tooltip("Segundos que tarda en caerse hacia atrás")]
    public float duracionCaida = 0.5f;
    [Tooltip("Encoger y destruir el objeto después de caer (esqueletos sí, guerrero no)")]
    public bool destruirAlMorir = true;
    [Tooltip("Segundos tumbado antes de desaparecer")]
    public float esperaAntesDeDesaparecer = 1f;

    [Header("Eventos")]
    public UnityEvent<int> OnDanio; // vida que queda
    public UnityEvent OnMuerte;

    public int VidaActual { get; private set; }
    public bool Muerto => VidaActual <= 0;

    void Awake()
    {
        VidaActual = vidaMaxima;
    }

    public void RecibirDanio(int cantidad)
    {
        if (Muerto) return;
        VidaActual = Mathf.Max(0, VidaActual - cantidad);
        Debug.Log(name + ": -" + cantidad + " de vida (" + VidaActual + "/" + vidaMaxima + ")");
        OnDanio?.Invoke(VidaActual);
        if (Muerto) StartCoroutine(Morir());
    }

    public void Curar()
    {
        VidaActual = vidaMaxima;
    }

    // Vuelve a la vida (lo usa el GameManager al reiniciar tras perder).
    // La posición sobre la mesa y el NavMeshAgent los recoloca PlaceOnTable.Colocar().
    public void Revivir()
    {
        StopAllCoroutines(); // por si aún estaba cayendo
        VidaActual = vidaMaxima;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f); // de pie otra vez
        foreach (Behaviour b in desactivarAlMorir) if (b != null) b.enabled = true;
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = true;
        Debug.Log(name + " ha revivido (" + VidaActual + "/" + vidaMaxima + ")");
    }

    IEnumerator Morir()
    {
        Debug.Log(name + " ha muerto");
        OnMuerte?.Invoke();

        foreach (Behaviour b in desactivarAlMorir) if (b != null) b.enabled = false;
        NavMeshAgent agente = GetComponent<NavMeshAgent>();
        if (agente != null) agente.enabled = false;
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false; // se queda congelado en la última pose

        // Caer hacia atrás (no hay animación de muerte)
        Quaternion inicio = transform.rotation;
        Quaternion fin = inicio * Quaternion.Euler(-90f, 0f, 0f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duracionCaida)
        {
            transform.rotation = Quaternion.Slerp(inicio, fin, t);
            yield return null;
        }
        transform.rotation = fin;

        if (!destruirAlMorir) yield break;

        yield return new WaitForSeconds(esperaAntesDeDesaparecer);

        // Encoger y desaparecer
        Vector3 escala = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            transform.localScale = Vector3.Lerp(escala, Vector3.zero, t);
            yield return null;
        }
        Destroy(gameObject);
    }
}
