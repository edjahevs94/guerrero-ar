using UnityEngine;

// Daño del guerrero: se llama desde WarriorController → On Golpe.
// Quita vida a los enemigos (con Vida) que estén delante y cerca.
public class AtaqueGuerrero : MonoBehaviour
{
    [Tooltip("Distancia máxima del golpe en metros")]
    public float alcance = 0.12f;

    [Tooltip("Ángulo total delante del guerrero en el que alcanza (grados)")]
    public float angulo = 90f;

    [Tooltip("Vida que quita a cada enemigo alcanzado")]
    public int danio = 1;

    public void Golpear()
    {
        int alcanzados = 0;
        Vector3 delante = transform.forward; delante.y = 0f; delante.Normalize();

        foreach (Vida v in FindObjectsByType<Vida>(FindObjectsSortMode.None))
        {
            if (v.gameObject == gameObject || v.Muerto) continue;

            Vector3 hacia = v.transform.position - transform.position;
            hacia.y = 0f;
            if (hacia.magnitude > alcance) continue;
            if (hacia.sqrMagnitude > 0.0001f && Vector3.Angle(delante, hacia) > angulo * 0.5f) continue;

            v.RecibirDanio(danio);
            alcanzados++;
        }

        Debug.Log("Golpe: " + alcanzados + " esqueletos alcanzados");
    }
}
