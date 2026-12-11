using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Controla la partida: esperar dado → combate → victoria (nueva ronda) / derrota (reiniciar).
// Muestra dos textos flotantes encima del guerrero: estado y vida.
public class GameManager : MonoBehaviour
{
    public enum Fase { EsperandoDado, Combate, Victoria, Derrota }

    [Header("Referencias")]
    public Vida vidaGuerrero;
    public PlaceOnTable colocadorGuerrero;
    public SkeletonSpawner spawner;

    [Header("Textos flotantes")]
    [Tooltip("Altura del texto de vida sobre los pies del guerrero (m)")]
    public float alturaVida = 0.26f;
    [Tooltip("Altura del texto de estado sobre los pies del guerrero (m)")]
    public float alturaEstado = 0.31f;
    public float tamanoVida = 0.18f;
    public float tamanoEstado = 0.22f;

    [Header("Prueba con teclado: R = reiniciar")]
    public bool tecladoPrueba = true;

    public Fase FaseActual { get; private set; } = Fase.EsperandoDado;
    public int Ronda { get; private set; } = 0;

    TextMeshPro textoEstado;
    TextMeshPro textoVida;
    DiceReader dado;
    Transform cam;

    void Start()
    {
        textoEstado = CrearTexto("Texto Estado", tamanoEstado, Color.white);
        textoVida = CrearTexto("Texto Vida", tamanoVida, new Color(1f, 0.35f, 0.35f));

        dado = FindAnyObjectByType<DiceReader>();
        if (dado != null) dado.OnDiceResult.AddListener(AlTirarDado);
        else Debug.LogWarning("GameManager: no encuentro el DiceReader");
    }

    void OnDestroy()
    {
        if (dado != null) dado.OnDiceResult.RemoveListener(AlTirarDado);
    }

    TextMeshPro CrearTexto(string nombre, float tamano, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.fontSize = tamano;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.rectTransform.sizeDelta = new Vector2(1f, 0.1f);
        t.text = "";
        return t;
    }

    void Update()
    {
        if (tecladoPrueba && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Reiniciar();

        if (vidaGuerrero == null || spawner == null) return;

        int vivos = ContarVivos();

        // Cambios de fase
        if (FaseActual != Fase.Derrota && vidaGuerrero.Muerto)
        {
            FaseActual = Fase.Derrota;
            spawner.enabled = false; // el dado ya no invoca hasta reiniciar
            Debug.Log("Partida: derrota en la ronda " + Ronda);
        }
        else if ((FaseActual == Fase.EsperandoDado || FaseActual == Fase.Victoria) && vivos > 0)
        {
            Ronda++;
            FaseActual = Fase.Combate;
            Debug.Log("Partida: empieza la ronda " + Ronda);
        }
        else if (FaseActual == Fase.Combate && vivos == 0)
        {
            FaseActual = Fase.Victoria;
            Debug.Log("Partida: ronda " + Ronda + " ganada");
        }

        ActualizarTextos(vivos);
    }

    int ContarVivos()
    {
        int n = 0;
        foreach (GameObject e in spawner.Vivos)
        {
            if (e == null) continue;
            Vida v = e.GetComponent<Vida>();
            if (v == null || !v.Muerto) n++;
        }
        return n;
    }

    void ActualizarTextos(int vivos)
    {
        switch (FaseActual)
        {
            case Fase.EsperandoDado: textoEstado.text = "Tira el dado"; break;
            case Fase.Combate:       textoEstado.text = "Ronda " + Ronda + " · Esqueletos: " + vivos; break;
            case Fase.Victoria:      textoEstado.text = "¡Ronda " + Ronda + " ganada! Tira el dado"; break;
            case Fase.Derrota:       textoEstado.text = "Has perdido. Tira el dado para volver a empezar"; break;
        }
        textoVida.text = "Vida " + vidaGuerrero.VidaActual + "/" + vidaGuerrero.vidaMaxima;

        // Seguir al guerrero y mirar siempre al jugador
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
        Vector3 pies = vidaGuerrero.transform.position;
        Colocar(textoEstado.transform, pies + Vector3.up * alturaEstado);
        Colocar(textoVida.transform, pies + Vector3.up * alturaVida);
    }

    void Colocar(Transform t, Vector3 pos)
    {
        t.position = pos;
        if (cam != null)
        {
            Vector3 dir = pos - cam.position;
            if (dir.sqrMagnitude > 0.0001f) t.rotation = Quaternion.LookRotation(dir);
        }
    }

    // El DiceReader llama a esto después de llamar al spawner.
    void AlTirarDado(int numero)
    {
        if (FaseActual != Fase.Derrota) return; // en juego normal ya lo gestiona el spawner
        Reiniciar();
        spawner.Invocar(numero); // la tirada que reinicia también empieza la ronda 1
    }

    public void Reiniciar()
    {
        if (vidaGuerrero == null || spawner == null) return;
        spawner.BorrarTodos();
        vidaGuerrero.Revivir();
        if (colocadorGuerrero != null) colocadorGuerrero.Colocar();
        spawner.enabled = true;
        Ronda = 0;
        FaseActual = Fase.EsperandoDado;
        Debug.Log("Partida: reiniciada");
    }
}
