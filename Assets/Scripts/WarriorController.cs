using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Events;

// Controla el movimiento del guerrero sobre el NavMesh y sus animaciones.
// Los gestos llamarán a: EmpezarAvanzar / PararAvanzar / Avanzar / GirarIzquierda / GirarDerecha
[RequireComponent(typeof(NavMeshAgent))]
public class WarriorController : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Metros que avanza en un paso (y distancia del objetivo al avanzar sin parar)")]
    public float distanciaPaso = 0.1f;
    [Tooltip("Grados que gira cada vez")]
    public float gradosGiro = 45f;
    [Tooltip("Segundos que tarda en girar")]
    public float duracionGiro = 0.25f;
    [Tooltip("Grados por segundo al girar de forma continua (gestos de palma)")]
    public float velocidadGiro = 90f;

    [Header("Animaciones (nombres de los estados en el Animator)")]
    public string estadoIdle = "WK_heavy_infantry_05_combat_idle";
    public string estadoAndar = "WK_heavy_infantry_06_combat_walk";
    public float fundido = 0.15f;

    [Header("Prueba con teclado en el Editor: W avanzar, A/D girar")]
    public bool tecladoPrueba = true;
    [Header("Ataque")]
    public string estadoAtaque = "WK_heavy_infantry_08_attack_B";
    [Tooltip("Duración total de la animación de ataque (s)")]
    public float duracionAtaque = 1.0f;
    [Tooltip("Momento del golpe dentro de la animación (s): ahí se hará el daño")]
    public float momentoGolpe = 0.4f;
    [Tooltip("Se lanza en el momento del golpe (para el combate)")]
    public UnityEvent OnGolpe;

    public bool Atacando { get; private set; }

    NavMeshAgent agent;
    Animator anim;
    bool avanzandoSinParar = false;
    bool girando = false;
    int giroContinuo = 0; // -1 izquierda, 1 derecha, 0 parado
    string estadoActual = "";

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false; // el movimiento lo hace el NavMeshAgent
    }

    void Update()
    {
        // Hasta que PlaceOnTable lo pone en la mesa, no hay agente activo
        if (!agent.enabled || !agent.isOnNavMesh) return;

        if (tecladoPrueba) LeerTeclado();
        if (giroContinuo != 0 && !girando && !Atacando)
            transform.Rotate(0f, giroContinuo * velocidadGiro * Time.deltaTime, 0f);
        if (avanzandoSinParar && !girando && !Atacando)
            MoverHacia(transform.position + transform.forward * distanciaPaso);
      
        bool moviendo = agent.velocity.sqrMagnitude > 0.0001f; // más de 1 cm/s
        
        if (!Atacando) CambiarAnimacion(moviendo ? estadoAndar : estadoIdle);
    }

    // ---------- Funciones públicas (para gestos / botones / eventos) ----------

    public void Avanzar() { if (!girando) MoverHacia(transform.position + transform.forward * distanciaPaso); }
    public void EmpezarAvanzar() { avanzandoSinParar = true; }
    public void PararAvanzar() { avanzandoSinParar = false; if (agent.isOnNavMesh) agent.ResetPath(); }
    public void GirarIzquierda() { if (!girando) StartCoroutine(Girar(-gradosGiro)); }
    public void GirarDerecha() { if (!girando) StartCoroutine(Girar(gradosGiro)); }
    public void EmpezarGirarIzquierda() { giroContinuo = -1; }
    public void EmpezarGirarDerecha() { giroContinuo = 1; }
    public void PararGirarIzquierda() { if (giroContinuo == -1) giroContinuo = 0; }
    public void PararGirarDerecha() { if (giroContinuo == 1) giroContinuo = 0; }

    public void Atacar()
    {
        if (Atacando || !agent.isOnNavMesh) return;
        StartCoroutine(RutinaAtaque());
    }
    // ---------- Interno ----------

    void MoverHacia(Vector3 destino)
    {
        // Si el destino se sale de la mesa, se queda en el borde
        if (NavMesh.SamplePosition(destino, out NavMeshHit hit, distanciaPaso, agent.areaMask))
            agent.SetDestination(hit.position);
    }

    IEnumerator Girar(float grados)
    {
        girando = true;
        if (agent.isOnNavMesh) agent.ResetPath();

        Quaternion inicio = transform.rotation;
        Quaternion fin = inicio * Quaternion.Euler(0f, grados, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duracionGiro;
            transform.rotation = Quaternion.Slerp(inicio, fin, t);
            yield return null;
        }
        transform.rotation = fin;
        girando = false;
    }

    void CambiarAnimacion(string estado)
    {
        if (anim == null || estado == estadoActual) return;
        anim.CrossFade(estado, fundido);
        estadoActual = estado;
    }

    void LeerTeclado()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return; // en las gafas sin teclado no hace nada

        if (kb.wKey.wasPressedThisFrame) EmpezarAvanzar();
        if (kb.wKey.wasReleasedThisFrame) PararAvanzar();
        if (kb.aKey.wasPressedThisFrame) GirarIzquierda();
        if (kb.dKey.wasPressedThisFrame) GirarDerecha();
        if (kb.spaceKey.wasPressedThisFrame) Atacar();
    }


    IEnumerator RutinaAtaque()
    {
        Atacando = true;
        agent.ResetPath(); // se para para atacar
        if (anim != null)
        {
            anim.CrossFade(estadoAtaque, 0.1f, 0, 0f); // empieza la animación desde el principio
            estadoActual = estadoAtaque;
        }

        yield return new WaitForSeconds(momentoGolpe);
        Debug.Log("Guerrero: ¡golpe!");
        OnGolpe?.Invoke();

        yield return new WaitForSeconds(Mathf.Max(0f, duracionAtaque - momentoGolpe));
        Atacando = false; // en el siguiente frame vuelve a idle/andar
    }
}
