using UnityEngine;
using UnityEngine.AI;
using Meta.XR.MRUtilityKit;

// Coloca este objeto encima de la mesa más cercana que esté delante del jugador.
// Se llama desde SceneNavigation → On Nav Mesh Initialized (cuando el NavMesh ya existe).
public class PlaceOnTable : MonoBehaviour
{
    [Tooltip("Distancia máxima para buscar el NavMesh cerca del centro de la mesa")]
    public float radioBusqueda = 0.5f;

    [Tooltip("Girar para mirar al jugador al colocarse")]
    public bool mirarAlJugador = true;

    // La mesa donde se colocó (la usarán después los goblins)
    public MRUKAnchor MesaActual { get; private set; }

    public void Colocar()
    {
        MRUKRoom room = MRUK.Instance != null ? MRUK.Instance.GetCurrentRoom() : null;
        if (room == null)
        {
            Debug.LogWarning("PlaceOnTable: no hay habitación cargada");
            return;
        }

        Transform cabeza = Camera.main.transform;
        Vector3 frente = cabeza.forward; frente.y = 0; frente.Normalize();

        // Elegir la mesa más cercana, penalizando las que están detrás del jugador
        MRUKAnchor mejor = null;
        float mejorPuntos = float.MaxValue;
        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (!anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE)) continue;

            Vector3 hacia = anchor.transform.position - cabeza.position; hacia.y = 0;
            float dist = hacia.magnitude;
            bool delante = Vector3.Dot(frente, hacia.normalized) > 0f;
            float puntos = delante ? dist : dist * 3f;

            if (puntos < mejorPuntos) { mejorPuntos = puntos; mejor = anchor; }
        }

        if (mejor == null)
        {
            Debug.LogWarning("PlaceOnTable: no se encontró ninguna mesa (TABLE) en la habitación");
            return;
        }

        // Punto del NavMesh más cercano al centro del tablero (por si hay un monitor en medio)
        if (!NavMesh.SamplePosition(mejor.transform.position, out NavMeshHit hit, radioBusqueda, NavMesh.AllAreas))
        {
            Debug.LogWarning("PlaceOnTable: la mesa " + mejor.name + " no tiene NavMesh cerca del centro");
            return;
        }

        // Colocar primero y luego activar el agente (si se activa lejos del NavMesh da error)
        transform.position = hit.position;
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.enabled = true;
            agent.Warp(hit.position);
        }

        if (mirarAlJugador)
        {
            Vector3 dir = cabeza.position - hit.position; dir.y = 0;
            if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
        }

        MesaActual = mejor;
        Debug.Log("Guerrero colocado en la mesa " + mejor.name);
    }
}