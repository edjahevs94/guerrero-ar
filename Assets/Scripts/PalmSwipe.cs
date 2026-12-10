using UnityEngine;
using UnityEngine.Events;

// Detecta golpes rápidos con la mano abierta: izquierda / derecha (bofetada) y abajo (karate chop).
// PalmaPose llama a PalmaAbierta() / PalmaCerrada().
public class PalmSwipe : MonoBehaviour
{
    [Tooltip("RightHandAnchor del Camera Rig")]
    public Transform mano;
    [Tooltip("Cabeza del jugador (CenterEyeAnchor). Si está vacío se usa la cámara principal")]
    public Transform cabeza;

    [Tooltip("Velocidad mínima de la mano (m/s) para contar como golpe")]
    public float velocidadMinima = 1.2f;
    [Tooltip("Segundos de espera tras un golpe (para que la vuelta de la mano no cuente)")]
    public float esperaTrasGolpe = 0.6f;
    [Tooltip("Velocidades mayores se ignoran (saltos cuando se pierde el seguimiento de la mano)")]
    public float velocidadMaxima = 8f;

    public UnityEvent OnGolpeIzquierda;
    public UnityEvent OnGolpeDerecha;
    public UnityEvent OnGolpeAbajo;

    bool palmaAbierta = false;
    Vector3 posAnterior;
    Vector3 velSuave;
    float bloqueadoHasta = 0f;

    public void PalmaAbierta() { palmaAbierta = true; }
    public void PalmaCerrada() { palmaAbierta = false; }

    void Start()
    {
        if (mano != null) posAnterior = mano.position;
    }

    void Update()
    {
        if (mano == null) return;

        // Velocidad de la mano, suavizada para quitar temblores
        Vector3 pos = mano.position;
        Vector3 vel = (pos - posAnterior) / Mathf.Max(Time.deltaTime, 0.0001f);
        posAnterior = pos;
        if (vel.magnitude > velocidadMaxima) { velSuave = Vector3.zero; return; }
        velSuave = Vector3.Lerp(velSuave, vel, 0.5f);

        if (!palmaAbierta || Time.time < bloqueadoHasta) return;
        if (velSuave.magnitude < velocidadMinima) return;

        // Izquierda/derecha según hacia dónde mira el jugador
        Transform cab = cabeza != null ? cabeza : Camera.main.transform;
        Vector3 derecha = cab.right; derecha.y = 0f; derecha.Normalize();

        float lateral = Vector3.Dot(velSuave, derecha); // + derecha, - izquierda
        float bajada = -velSuave.y;                     // + hacia abajo

        if (bajada > Mathf.Abs(lateral) && bajada >= velocidadMinima)
        {
            Debug.Log("Gesto: golpe abajo (karate chop)");
            OnGolpeAbajo?.Invoke();
        }
        else if (Mathf.Abs(lateral) >= velocidadMinima)
        {
            if (lateral < 0f) { Debug.Log("Gesto: golpe izquierda"); OnGolpeIzquierda?.Invoke(); }
            else { Debug.Log("Gesto: golpe derecha"); OnGolpeDerecha?.Invoke(); }
        }
        else return;

        bloqueadoHasta = Time.time + esperaTrasGolpe;
    }
}
