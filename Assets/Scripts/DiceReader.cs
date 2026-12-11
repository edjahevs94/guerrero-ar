using UnityEngine;
using UnityEngine.Events;

// Lee el número del dado cuando se queda quieto después de moverse.
[RequireComponent(typeof(Rigidbody))]
public class DiceReader : MonoBehaviour
{
    [Header("Número en cada cara (dirección local del dado)")]
    public int caraArriba = 2; // +Y
    public int caraAbajo = 5; // -Y
    public int caraDerecha = 4; // +X
    public int caraIzquierda = 3; // -X
    public int caraDelante = 1; // +Z
    public int caraDetras = 6; // -Z

    [Header("Detección")]
    [Tooltip("Velocidad por debajo de la cual se considera quieto")]
    public float velocidadQuieto = 0.05f;
    [Tooltip("Segundos que debe estar quieto para leer el resultado")]
    public float tiempoQuieto = 0.5f;
    [Tooltip("1 = cara perfectamente hacia arriba. Menos = acepta más inclinación")]
    [Range(0f, 1f)] public float alineacionMinima = 0.9f;

    [Header("Evento con el resultado (1-6)")]
    public UnityEvent<int> OnDiceResult;

    public int UltimoResultado { get; private set; }

    Rigidbody rb;
    bool esperandoResultado = false; // solo lee después de que el dado se haya movido
    float tiempoParado = 0f;

    [Tooltip("Solo cuenta la tirada si el dado ha estado en la mano (evita contar la caída inicial)")]
    public bool soloTrasAgarrar = true;
    bool yaTuvoFisica = false; // el kinematic del principio (esperando la malla) no cuenta como agarrar
    bool fueAgarrado = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Mientras se agarra con la mano, el Rigidbody es kinematic: no leer.
        if (rb.isKinematic)
        {
            if (yaTuvoFisica) fueAgarrado = true; // agarrado por la mano (no la espera inicial)
            tiempoParado = 0f;
            return;
        }
        yaTuvoFisica = true;

        bool quieto = rb.linearVelocity.magnitude < velocidadQuieto &&
                      rb.angularVelocity.magnitude < velocidadQuieto;

        if (!quieto)
        {
            if (!soloTrasAgarrar || fueAgarrado)
                esperandoResultado = true; // se ha lanzado / se está moviendo
            tiempoParado = 0f;
            return;
        }

        if (!esperandoResultado) return;

        tiempoParado += Time.deltaTime;
        if (tiempoParado < tiempoQuieto) return;

        int resultado = LeerCara();
        if (resultado == 0)
        {
            // Inclinado (apoyado en algo): no cuenta, esperar a que se mueva otra vez.
            Debug.Log("Dado inclinado, tíralo otra vez");
            esperandoResultado = false;
            return;
        }

        esperandoResultado = false;
        fueAgarrado = false; // la próxima tirada necesita volver a cogerlo
        UltimoResultado = resultado;
        Debug.Log("Dado: " + resultado);
        OnDiceResult?.Invoke(resultado);
    }

    // Devuelve el número de la cara que mira hacia arriba, o 0 si está inclinado.
    public int LeerCara()
    {
        Vector3[] dirs = {
            transform.up, -transform.up,
            transform.right, -transform.right,
            transform.forward, -transform.forward
        };
        int[] numeros = {
            caraArriba, caraAbajo,
            caraDerecha, caraIzquierda,
            caraDelante, caraDetras
        };

        int mejor = 0;
        float maxDot = -1f;
        for (int i = 0; i < dirs.Length; i++)
        {
            float d = Vector3.Dot(dirs[i], Vector3.up);
            if (d > maxDot) { maxDot = d; mejor = i; }
        }

        return maxDot >= alineacionMinima ? numeros[mejor] : 0;
    }
}