# Contexto del proyecto guerreroar / BatallAR (actualizado 9 de diciembre de 2026)

## Forma de trabajo (IMPORTANTE)
- **No modificar nada del proyecto sin avisar antes.** Claude diagnostica leyendo archivos de escena, `.meta` y logs, **propone** el cambio y el usuario lo hace en Unity o lo aprueba.
- Si hace falta crear o editar un archivo (por ejemplo, un script C#), Claude **avisa primero y espera el permiso**.
- Se trabaja **paso a paso**: el usuario hace el cambio en Unity, **guarda la escena (Ctrl + S)** y Claude revisa el `.unity` guardado para confirmarlo.
  - Si la escena no tiene los cambios, normalmente es que no se guardó: hay un `*` en la pestaña o se cambió otra escena.
- Idioma: español.

## El proyecto
- **Unity 6000.5.0f1**, URP, realidad mixta para **Meta Quest 3**.
- Paquetes: Meta MR Utility Kit (MRUK) 210, Meta Interaction SDK 210, OpenXR + Meta XR Feature, AR Foundation 6.5.
- **Repositorio:** https://github.com/edjahevs94/guerrero-ar (rama `master`). `.gitignore` de Unity ya creado.
- Escena principal (la única en Build Settings): `Assets/Scenes/SampleScene.unity`.
  - `[BuildingBlock] Camera Rig`: OVRManager, Tracking Origin = **Floor Level** (Y = 0 es el suelo real), Hand Tracking = Controllers And Hands.
  - `[BuildingBlock] Passthrough`
  - `[BuildingBlock] MR Utility Kit`: Data Source = Device With Prefab Fallback.
  - `[BuildingBlock] EffectMesh - Global Mesh`: material `Wireframe`, **Colliders ✅**.
  - `OVRComprehensiveInteractionRig`: manos y mandos.
  - Dado `Dice_d6_Plastic Glossy Pure blue` (asset `Assets/Dice_6`).
  - `Directional Light`: rotación (50, -30, 0), sin sombras.
  - Guerrero `ToonRTS_demo_Knight` (asset `Assets/Toon_RTS_demo`).

## Objetivo: BatallAR (enunciado resumido)
- **Dado virtual** que se lanza y choca con lo real: paredes, mesas, objetos.
- **Menú:** color del dado, tamaño del dado y activar/anular la gravedad.
- **Guerrero** (el enunciado dice "robot"; usamos el caballero de Toon RTS) controlado por gestos.
- **Dado para invocar:** el número que sale indica cuántos goblins aparecen (un 6 → 6 goblins).
- **Combate (decidido 9-dic, cambia el enunciado): NO depende del dado.**
  - **Daño fijo** del guerrero (de momento).
  - Los **goblins van hacia el guerrero y le atacan**. El guerrero tiene **vida** y **puede perder**.
  - **Victoria** = matar a todos los goblins → se vuelve a tirar el dado para **otra ronda**.
- El guerrero y los enemigos **no atraviesan objetos** y les afecta la gravedad.
- La malla del entorno se muestra pegada a las superficies.
- **Gestos:**
  - **Pulgar arriba:** trae el dado de vuelta a la mano. **Decidido:** no crea uno nuevo.
  - Palma abierta tipo karate chop: el guerrero ataca.
  - Palma abierta girada a la izquierda o a la derecha: el guerrero gira.
  - Dedo apuntando adelante: el guerrero avanza.

## Estado

| Requisito | Estado |
|---|---|
| Escaneo y malla visible | ✅ Funciona (también como APK) |
| Colisiones con lo real (EffectMesh Colliders) | ✅ |
| Dado que se agarra con la mano, se lanza y choca | ✅ Probado en gafas |
| Guerrero en la escena con animación de reposo | ✅ Probado en gafas |
| Leer el número del dado (`DiceReader.cs`) | ✅ Probado en gafas, los números coinciden |
| NavMesh sobre la malla y movimiento del guerrero | ❌ Siguiente paso |
| Gestos | ❌ |
| Goblins según el dado | ❌ (falta un modelo de goblin; el demo de Toon RTS solo trae el caballero) |
| Combate y daño | ❌ |
| Menú (color, tamaño, gravedad) | ❌ |

## Detalles de lo hecho

### Malla de la habitación
- Se ve desde el Editor con Link y también como APK.
- El error de APK `ERROR_PACKAGE_UNTRUSTED(-10035)` era por **no tener cuenta de desarrollador** configurada. Ya está resuelto.
- En el Editor con Link: **gafas puestas → entrar en Link → Ctrl + P**. Si Link está inestable (en el log: `The pipe has been ended`), MRUK da `Found 0 room V1 anchors` → `Loading prefab room N` y no hay malla. Solución: reconectar Link y volver a darle a Play.
  - Si se da a Play antes, MRUK no encuentra la habitación en 5000 ms y carga una habitación de ejemplo, que no tiene malla.
  - En la app Meta Horizon Link del PC, *Settings → Developer*: Passthrough over Link y Spatial Data over Link activados.

### Dado
- Posición (0, 1, 0.4), escala 0.08 (unos 11 cm), BoxCollider del prefab.
- `ISDK_HandGrabInteraction` (hijo del dado) + `Grabbable` (Throw When Unselected ✅) + `Rigidbody`.
- Rigidbody: Use Gravity ✅, **Is Kinematic ✅ al inicio**.
  - *EffectMesh → On Global Mesh Load Complete* pone `Rigidbody.isKinematic = false`. Así el dado no cae antes de que cargue la malla.
- Mejora opcional: Collision Detection **Continuous Dynamic** e **Interpolate**, si al lanzarlo rápido atraviesa la malla.

### Lectura del dado: `Assets/Scripts/DiceReader.cs` (componente en el dado)
- Caras según la dirección local del dado:

  | Dirección | Número |
  |---|---|
  | +Y | 2 |
  | −Y | 5 |
  | +X | 4 |
  | −X | 3 |
  | +Z | 1 |
  | −Z | 6 |

  Se vio con el gizmo en modo **Local** (tecla X en la Scene view). Las caras opuestas suman 7.
- **Cuándo lee:** solo después de que el dado se haya movido. No lee mientras está agarrado (kinematic). Lee tras **0.5 s quieto** (velocidad < 0.05).
- **Si queda inclinado** (alineación < 0.9) no da resultado y escribe "Dado inclinado".
- **Qué produce:** `Debug.Log("Dado: X")` + evento **`OnDiceResult(int)`**, para conectarlo al GameManager y los goblins. También guarda el número en la propiedad `UltimoResultado`.
- **Ver los resultados:** en la Console, escribir **`Dado`** en el buscador u ocultar los avisos (⚠). Hay más de 999 avisos `MRUK EnableWorldLock…` que son normales pero tapan todo.
- **Si la malla no carga,** el dado se queda kinematic y no da resultado.

### Guerrero (Toon RTS demo)
- `Assets/Toon_RTS_demo/`: `models/ToonRTS_demo_Knight.FBX` (rig Generic) y material `DemoMat` (URP/Lit).
- Animaciones en `animations/`:

  | Animación | En bucle |
  |---|---|
  | `combat_idle` | sí |
  | `combat_walk` | sí |
  | `charge` | sí |
  | `attack_B` | no |

- `Knight_Animator.controller`: estado por defecto `WK_heavy_infantry_05_combat_idle`.
- En la escena: posición **(0, 0, 1.5)**, rotación **(0, 180, 0)**, escala 1, Animator con `Knight_Animator`.
- La escena de demostración `sample_scene/ToonRTS__SampleScene.unity` **no debe ir en Build Settings**.
- La luz es necesaria aunque sea realidad aumentada: el passthrough no ilumina los objetos virtuales con URP/Lit.

## Plan (orden propuesto)
1. ~~Colocar el guerrero y probarlo en las gafas~~ ✅ → hacer un **commit**, que debe incluir `Toon_RTS_demo/`.
2. ~~**Leer el número del dado**~~ ✅ (`DiceReader.cs`). Pendiente más adelante: mostrar el número en un texto flotante.
3. **NavMesh en tiempo real sobre la malla escaneada** (SIGUIENTE).
   - No hay que instalar nada: MRUK trae el componente **`SceneNavigation`** (puede usar `GLOBAL_MESH`) y el paquete AI Navigation 1.1.4 ya está.
   - Ajustar el agente (radio, altura, cuánto puede subir) al tamaño del caballero.
   - **Cuidado:** con la malla 3D, las mesas también parecen "suelo". Hay que limitar el NavMesh al suelo real.
   - Poner un `NavMeshAgent` en el guerrero y hacer un script de prueba para que avance, con `combat_walk` al moverse e `idle` al parar.
   - Los goblins usarán este mismo NavMesh.
4. **Gestos** con Interaction SDK.
   - El pulgar arriba ya viene listo en el SDK.
   - Apuntar y palma abierta: Shape Recognizer.
   - Karate chop y giro de palma: Shape + Transform/Velocity Recognizer.
   - Cada gesto llama a una función del guerrero.
5. **Goblins:** conseguir el modelo e invocar N según el dado.
6. **Combate:**
   - Script de **vida** compartido por el guerrero y los goblins.
   - **IA de goblin:** NavMeshAgent hacia el guerrero y ataque cada X segundos al estar cerca.
   - **Ataque del guerrero:** daño fijo a los goblins de delante.
   - **GameManager** con fases: esperar dado → combate → victoria (nueva ronda) / derrota.
   - **Interfaz:** vida del guerrero y goblins restantes.
7. **Menú:** panel de Interaction SDK con botones Poke y slider (color = material, tamaño = escala, gravedad = `useGravity` / `Physics.gravity`).

## Herramientas para diagnosticar
- Log del Editor: `Logs/Editor.log`. Buscar `MRUK Shared:` y `Loading prefab room`.
  - Correcto: `Found 1 room V1 anchors` y `Finished BVH worker thread for global mesh`.
- Log del visor:
  ```
  "C:\Program Files\Unity\Hub\Editor\6000.5.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" logcat
  ```
  Buscar `MRUK` y `PACKAGE_UNTRUSTED`.
- Nombre del paquete: sigue siendo `com.DefaultCompany.VRTemplate` (Company: `DefaultCompany`). **Pendiente** cambiarlo por uno propio.
- Cambios que Unity hace solo y no importan: `OpenXRPackageSettings.asset` y `SampleScene.scenetemplate`.
