using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Rendering;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;

// Menú del dado: color, tamaño y gravedad.
// Va en el objeto "Menu" (que siempre está activo); el panel visual es un hijo que se muestra/oculta.
// Alternar() lo llama el puño de la mano izquierda (RockPose → When Selected).
public class MenuDado : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("El panel visual del menú (hijo de este objeto). Empieza oculto.")]
    public GameObject panel;
    [Tooltip("El Rigidbody del dado")]
    public Rigidbody dado;

    [Header("Colocación delante del jugador")]
    [Tooltip("Distancia delante de los ojos (m)")]
    public float distancia = 0.4f;
    [Tooltip("Cuánto más bajo que los ojos (m)")]
    public float bajar = 0.1f;

    [Header("Opciones")]
    public Color[] colores = { Color.white, Color.red, Color.green, Color.yellow, new Color(0.6f, 0.3f, 1f) };
    public string[] nombresColores = { "Original", "Rojo", "Verde", "Amarillo", "Morado" };
    [Tooltip("Multiplicadores del tamaño original del dado")]
    public float[] tamanos = { 0.7f, 1f, 1.5f };
    public string[] nombresTamanos = { "Pequeño", "Normal", "Grande" };

    [Header("Botones creados por código")]
    [Tooltip("Donde se crean los botones al empezar (el UIBackplate del panel, que tiene Vertical Layout Group). Vacío = no crear.")]
    public RectTransform contenedorBotones;
    public Color colorBoton = new Color(0.2f, 0.35f, 0.8f);

    [Header("Textos de los botones (se rellenan solos si se crean por código)")]
    public TMP_Text textoColor;
    public TMP_Text textoTamano;
    public TMP_Text textoGravedad;
    public TMP_Text textoMalla;
    public TMP_Text textoOclusion;

    [Header("Entorno")]
    [Tooltip("El EffectMesh de la malla escaneada (wireframe)")]
    public EffectMesh malla;
    [Tooltip("Material invisible que tapa lo virtual (InvisibleOccluder de MRUK)")]
    public Material materialOclusion;
    [Tooltip("Diagnóstico: pinta de rojo semitransparente la malla de oclusión (marcar antes de activar la oclusión)")]
    public bool verOclusor = false;

    [Header("Prueba con teclado: M = abrir/cerrar")]
    public bool tecladoPrueba = true;

    public bool Abierto => panel != null && panel.activeSelf;

    Renderer rendDado;
    Color colorOriginal = Color.white;
    string propColor = null;
    Vector3 escalaOriginal = Vector3.one;
    int indiceColor = 0;
    int indiceTamano = 1;
    bool oclusionActiva = false;
    Material matOclusion;
    readonly List<GameObject> oclusores = new List<GameObject>();

    void Start()
    {
        if (dado != null)
        {
            rendDado = dado.GetComponentInChildren<Renderer>();
            escalaOriginal = dado.transform.localScale;
            if (rendDado != null)
            {
                Material m = rendDado.material; // copia propia del material
                if (m.HasProperty("_BaseColor")) propColor = "_BaseColor";
                else if (m.HasProperty("_Color")) propColor = "_Color";
                if (propColor != null) colorOriginal = m.GetColor(propColor);
            }
        }
        indiceTamano = Mathf.Clamp(System.Array.IndexOf(tamanos, 1f), 0, tamanos.Length - 1);
        CrearBotones();
        if (panel != null) panel.SetActive(false);
        ActualizarTextos();
    }

    void Update()
    {
        if (tecladoPrueba && Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            Alternar();
    }

    // ---- Abrir / cerrar ----

    public void Alternar()
    {
        if (Abierto) Cerrar();
        else Abrir();
    }

    public void Abrir()
    {
        if (panel == null) return;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 delante = cam.transform.forward; delante.y = 0f;
            if (delante.sqrMagnitude < 0.0001f) delante = Vector3.forward;
            delante.Normalize();
            transform.position = cam.transform.position + delante * distancia + Vector3.down * bajar;
            transform.rotation = Quaternion.LookRotation(delante); // de cara al jugador
        }
        panel.SetActive(true);
        ActualizarTextos();
        Debug.Log("Menú abierto");
    }

    public void Cerrar()
    {
        if (panel != null) panel.SetActive(false);
        Debug.Log("Menú cerrado");
    }

    // ---- Opciones del dado ----

    public void SiguienteColor()
    {
        if (colores.Length == 0) return;
        indiceColor = (indiceColor + 1) % colores.Length;
        if (rendDado != null && propColor != null)
        {
            // El primer color ("Original") deja el color que tenía el material
            Color c = indiceColor == 0 ? colorOriginal : colores[indiceColor];
            rendDado.material.SetColor(propColor, c);
        }
        ActualizarTextos();
    }

    public void MasGrande()
    {
        if (indiceTamano < tamanos.Length - 1) indiceTamano++;
        AplicarTamano();
    }

    public void MasPequeno()
    {
        if (indiceTamano > 0) indiceTamano--;
        AplicarTamano();
    }

    void AplicarTamano()
    {
        if (dado != null && tamanos.Length > 0)
            dado.transform.localScale = escalaOriginal * tamanos[indiceTamano];
        ActualizarTextos();
    }

    public void AlternarGravedad()
    {
        if (dado == null) return;
        dado.useGravity = !dado.useGravity;
        if (!dado.isKinematic && !dado.useGravity)
        {
            // Al quitarla, que no siga cayendo con la velocidad que llevaba
            dado.linearVelocity = Vector3.zero;
            dado.angularVelocity = Vector3.zero;
        }
        else if (!dado.isKinematic)
        {
            dado.WakeUp();
        }
        ActualizarTextos();
    }

    // ---- Entorno: malla visible y oclusión ----

    // Muestra u oculta el wireframe. Las colisiones siguen funcionando.
    public void AlternarMalla()
    {
        if (malla == null) { Debug.LogWarning("MenuDado: falta asignar la malla"); return; }
        malla.HideMesh = !malla.HideMesh;
        ActualizarTextos();
    }

    // Activa una copia invisible de la malla escaneada que tapa lo virtual que queda detrás (dado bajo la mesa, etc.)
    public void AlternarOclusion()
    {
        oclusionActiva = !oclusionActiva;
        if (oclusionActiva && oclusores.Count == 0) CrearOclusores();
        foreach (GameObject o in oclusores) if (o != null) o.SetActive(oclusionActiva);
        Debug.Log("Oclusión: " + (oclusionActiva ? "Sí" : "No") + " (" + oclusores.Count + " mallas)");
        ActualizarTextos();
    }

    void CrearOclusores()
    {
        if (malla == null || materialOclusion == null)
        {
            Debug.LogWarning("MenuDado: falta la malla o el material de oclusión");
            return;
        }
        if (matOclusion == null)
        {
            matOclusion = new Material(materialOclusion);
            matOclusion.renderQueue = 1999; // antes que los objetos normales (2000), para poder taparlos
        }
        foreach (var kv in malla.EffectMeshObjects)
        {
            EffectMesh.EffectMeshObject emo = kv.Value;
            if (emo == null || emo.effectMeshGO == null || emo.mesh == null) continue;
            GameObject go = new GameObject("Oclusor");
            go.transform.SetParent(emo.effectMeshGO.transform, false); // misma posición que la malla
            go.AddComponent<MeshFilter>().sharedMesh = emo.mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = matOclusion;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            oclusores.Add(go);

            if (verOclusor)
            {
                // Capa roja semitransparente encima (no tapa nada, solo sirve para ver dónde está el oclusor)
                GameObject rojo = new GameObject("Oclusor (ver)");
                rojo.transform.SetParent(emo.effectMeshGO.transform, false);
                rojo.AddComponent<MeshFilter>().sharedMesh = emo.mesh;
                MeshRenderer mrRojo = rojo.AddComponent<MeshRenderer>();
                mrRojo.sharedMaterial = CrearMaterialRojo();
                mrRojo.shadowCastingMode = ShadowCastingMode.Off;
                oclusores.Add(rojo);
            }
        }
        if (oclusores.Count == 0) Debug.LogWarning("MenuDado: la malla de la habitación aún no ha cargado");
    }

    Material CrearMaterialRojo()
    {
        Material m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetFloat("_Surface", 1f); // transparente
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = 3000;
        m.SetColor("_BaseColor", new Color(1f, 0f, 0f, 0.35f));
        return m;
    }

    // ---- Botones (se crean dentro del panel; se pulsan con el dedo gracias al PointableCanvas del panel) ----

    void CrearBotones()
    {
        if (contenedorBotones == null) return;
        textoColor = CrearBoton("Color", SiguienteColor);
        textoTamano = CrearEtiqueta("Tamaño");
        CrearBoton("Más grande", MasGrande);
        CrearBoton("Más pequeño", MasPequeno);
        textoGravedad = CrearBoton("Gravedad", AlternarGravedad);
        textoMalla = CrearBoton("Malla", AlternarMalla);
        textoOclusion = CrearBoton("Oclusión", AlternarOclusion);
    }

    TMP_Text CrearBoton(string texto, UnityAction accion)
    {
        GameObject go = new GameObject("Boton " + texto, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(contenedorBotones, false);
        ((RectTransform)go.transform).sizeDelta = new Vector2(452f, 58f);
        Image img = go.GetComponent<Image>();
        img.color = colorBoton;
        Button b = go.GetComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(accion);
        return CrearTexto(go.transform, texto, true);
    }

    TMP_Text CrearEtiqueta(string texto)
    {
        GameObject go = new GameObject("Etiqueta " + texto, typeof(RectTransform));
        go.transform.SetParent(contenedorBotones, false);
        ((RectTransform)go.transform).sizeDelta = new Vector2(452f, 44f);
        return CrearTexto(go.transform, texto, false);
    }

    TMP_Text CrearTexto(Transform padre, string texto, bool enBoton)
    {
        GameObject go = new GameObject("Texto", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = 32;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false; // el clic lo recibe la imagen del botón
        return t;
    }

    void ActualizarTextos()
    {
        if (textoColor != null && nombresColores.Length > 0)
            textoColor.text = "Color: " + nombresColores[Mathf.Min(indiceColor, nombresColores.Length - 1)];
        if (textoTamano != null && nombresTamanos.Length > 0)
            textoTamano.text = "Tamaño: " + nombresTamanos[Mathf.Min(indiceTamano, nombresTamanos.Length - 1)];
        if (textoGravedad != null && dado != null)
            textoGravedad.text = "Gravedad: " + (dado.useGravity ? "Sí" : "No");
        if (textoMalla != null && malla != null)
            textoMalla.text = "Malla: " + (malla.HideMesh ? "No" : "Sí");
        if (textoOclusion != null)
            textoOclusion.text = "Oclusión: " + (oclusionActiva ? "Sí" : "No");
    }
}
