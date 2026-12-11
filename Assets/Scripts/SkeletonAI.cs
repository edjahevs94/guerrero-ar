using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// IA del esqueleto: perseguir al guerrero y atacarle al llegar.
[RequireComponent(typeof(NavMeshAgent))]
public class SkeletonAI : MonoBehaviour
{
    [Header("Ataque")]
    [Tooltip("Distancia al guerrero (m) a la que se para y ataca")]
    public float distanciaAtaque = 0.08f;
    [Tooltip("Segundos entre un ataque y el siguiente")]
    public float tiempoEntreAtaques = 1.5f;
    public float duracionAtaque = 1.0f;
    [Tooltip("Momento del golpe dentro de la animación (s)")]
    public float momentoGolpe = 0.4f;
    public int danio = 1;

    [Header("Animaciones (nombres de los estados en el Animator)")]
    public string estadoIdle = "UD_infantry_05_combat_idle";
    public string estadoAndar = "UD_infantry_06_combat_walk";
    public string estadoAtaque = "UD_infantry_07_attack_A";
    public float fundido = 0.15f;

    NavMeshAgent agent;
    Animator anim;
    Vida miVida;
    Transform objetivo;
    Vida vidaObjetivo;
    bool atacando = false;
    float proximoAtaque = 0f;
    string estadoActual = "";

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
        miVida = GetComponent<Vida>();
    }

    void Start()
    {
        // El objetivo es el guerrero (el único con WarriorController)
        WarriorController guerrero = FindAnyObjectByType<WarriorController>();
        if (guerrero != null)
        {
            objetivo = guerrero.transform;
            vidaObjetivo = guerrero.GetComponent<Vida>();
        }
        proximoAtaque = Time.time + 0.5f; // pequeña pausa al aparecer
    }

    void Update()
    {
        if (miVida != null && miVida.Muerto) return;
        if (!agent.enabled || !agent.isOnNavMesh || objetivo == null) return;
        if (atacando) return;

        // Si el guerrero ha muerto, quedarse quieto
        if (vidaObjetivo != null && vidaObjetivo.Muerto)
        {
            agent.ResetPath();
            CambiarAnimacion(estadoIdle);
            return;
        }

        Vector3 hacia = objetivo.position - transform.position; hacia.y = 0f;
        if (hacia.magnitude > distanciaAtaque)
        {
            agent.SetDestination(objetivo.position);
        }
        else
        {
            agent.ResetPath();
            if (hacia.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(hacia);
            if (Time.time >= proximoAtaque) StartCoroutine(Atacar());
        }

        bool moviendo = agent.velocity.sqrMagnitude > 0.0001f;
        if (!atacando) CambiarAnimacion(moviendo ? estadoAndar : estadoIdle);
    }

    IEnumerator Atacar()
    {
        atacando = true;
        proximoAtaque = Time.time + tiempoEntreAtaques;
        if (anim != null)
        {
            anim.CrossFade(estadoAtaque, 0.1f, 0, 0f);
            estadoActual = estadoAtaque;
        }

        yield return new WaitForSeconds(momentoGolpe);

        // Solo hace daño si sigue cerca y los dos están vivos
        bool vivo = miVida == null || !miVida.Muerto;
        Vector3 hacia = objetivo.position - transform.position; hacia.y = 0f;
        if (vivo && vidaObjetivo != null && hacia.magnitude <= distanciaAtaque * 1.5f)
            vidaObjetivo.RecibirDanio(danio);

        yield return new WaitForSeconds(Mathf.Max(0f, duracionAtaque - momentoGolpe));
        atacando = false;
    }

    void CambiarAnimacion(string estado)
    {
        if (anim == null || estado == estadoActual) return;
        anim.CrossFade(estado, fundido);
        estadoActual = estado;
    }
}
