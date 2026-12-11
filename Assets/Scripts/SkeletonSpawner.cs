using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Meta.XR.MRUtilityKit;

// Invoca N esqueletos sobre la mesa del guerrero (lo llama DiceReader.OnDiceResult).
public class SkeletonSpawner : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject prefabEsqueleto;
    [Tooltip("El PlaceOnTable del caballero (para saber en qué mesa está)")]
    public PlaceOnTable colocadorGuerrero;
    [Tooltip("El NavMeshAgent del caballero (para copiar su tipo de agente)")]
    public NavMeshAgent agenteGuerrero;

    [Header("Colocación")]
    [Tooltip("Distancia mínima al guerrero (m)")]
    public float distanciaMinimaGuerrero = 0.15f;
    [Tooltip("Distancia mínima entre esqueletos (m)")]
    public float separacionEntreEsqueletos = 0.06f;
    public int intentosPorEsqueleto = 40;

    [Header("Reglas")]
    [Tooltip("Solo invoca si no queda ningún esqueleto vivo (una ronda cada vez)")]
    public bool soloSiNoQuedan = true;

    [Header("Prueba con teclado en el Editor: teclas 1-6")]
    public bool tecladoPrueba = true;

    public List<GameObject> Vivos { get; } = new List<GameObject>();

    void Update()
    {
        if (!tecladoPrueba || Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame) Invocar(1);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) Invocar(2);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) Invocar(3);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) Invocar(4);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) Invocar(5);
        if (Keyboard.current.digit6Key.wasPressedThisFrame) Invocar(6);
    }

    public void Invocar(int cantidad)
    {
        if (!enabled) return; // desactivado por el GameManager (partida perdida)
        Vivos.RemoveAll(e => e == null);
        if (soloSiNoQuedan && Vivos.Count > 0)
        {
            Debug.Log("Spawner: todavía quedan " + Vivos.Count + " esqueletos, no se invocan más");
            return;
        }

        MRUKAnchor mesa = colocadorGuerrero != null ? colocadorGuerrero.MesaActual : null;
        if (mesa == null || !mesa.PlaneRect.HasValue || prefabEsqueleto == null || agenteGuerrero == null)
        {
            Debug.LogWarning("Spawner: falta la mesa del guerrero o alguna referencia");
            return;
        }

        Rect rect = mesa.PlaneRect.Value; // tablero en coordenadas locales (X, Y) de la mesa
        Vector3 posGuerrero = agenteGuerrero.transform.position;
        int creados = 0;

        for (int i = 0; i < cantidad; i++)
        {
            for (int intento = 0; intento < intentosPorEsqueleto; intento++)
            {
                // Punto al azar del tablero
                Vector3 local = new Vector3(Random.Range(rect.xMin, rect.xMax), Random.Range(rect.yMin, rect.yMax), 0f);
                Vector3 punto = mesa.transform.TransformPoint(local);

                if (!NavMesh.SamplePosition(punto, out NavMeshHit hit, 0.05f, NavMesh.AllAreas)) continue;
                if (Vector3.Distance(hit.position, posGuerrero) < distanciaMinimaGuerrero) continue;
                if (DemasiadoCerca(hit.position)) continue;

                // Mirando hacia el guerrero
                Vector3 dir = posGuerrero - hit.position; dir.y = 0f;
                Quaternion rot = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : Quaternion.identity;

                GameObject esqueleto = Instantiate(prefabEsqueleto, hit.position, rot);
                NavMeshAgent agente = esqueleto.GetComponent<NavMeshAgent>();
                if (agente != null)
                {
                    agente.agentTypeID = agenteGuerrero.agentTypeID; // mismo NavMesh pequeño que el guerrero
                    agente.enabled = true;
                    agente.Warp(hit.position);
                }

                Vivos.Add(esqueleto);
                creados++;
                break;
            }
        }

        Debug.Log("Spawner: invocados " + creados + " de " + cantidad + " esqueletos");
    }

    // Borra todos los esqueletos (reinicio de partida)
    public void BorrarTodos()
    {
        foreach (GameObject e in Vivos) if (e != null) Destroy(e);
        Vivos.Clear();
    }

    bool DemasiadoCerca(Vector3 p)
    {
        foreach (GameObject e in Vivos)
            if (e != null && Vector3.Distance(e.transform.position, p) < separacionEntreEsqueletos) return true;
        return false;
    }
}
