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
  - Guerrero `ToonRTS_demo_Knight` (asset `Assets/Toon_RTS_demo`), en miniatura.
  - `SceneNavigation`: NavMesh de MRUK sobre las mesas.

## Objetivo: BatallAR (enunciado resumido)
- **Dado virtual** que se lanza y choca con lo real: paredes, mesas, objetos.
- **Menú:** color del dado, tamaño del dado y activar/anular la gravedad. Añadido por el usuario (11-dic): mostrar/ocultar la malla y activar/desactivar la oclusión (que el dado no se vea debajo de la mesa).
- **Guerrero** (el enunciado dice "robot"; usamos el caballero de Toon RTS) controlado por gestos.
- **Dado para invocar:** el número que sale indica cuántos enemigos aparecen (un 6 → 6). **Decidido 10-dic:** los enemigos son **esqueletos** (Toon RTS Undead demo), no goblins.
- **Combate (decidido 9-dic, cambia el enunciado): NO depende del dado.**
  - **Daño fijo** del guerrero (de momento).
  - Los **esqueletos van hacia el guerrero y le atacan**. El guerrero tiene **vida** y **puede perder**.
  - **Victoria** = matar a todos los esqueletos → se vuelve a tirar el dado para **otra ronda**.
- **Escala, decidido 9-dic: "modo mesa".** El guerrero es **pequeño (~15–18 cm)** y la batalla ocurre **sobre una mesa real**, como un juego de mesa. El dado se tira sobre la misma mesa.
- El guerrero y los enemigos **no atraviesan objetos** y les afecta la gravedad.
- La malla del entorno se muestra pegada a las superficies.
- **Gestos:**
  - **Pulgar arriba:** trae el dado de vuelta a la mano. **Decidido:** no crea uno nuevo.
  - Palma abierta tipo karate chop: el guerrero ataca.
  - Palma abierta girada a la izquierda o a la derecha: el guerrero gira. **Decidido 10-dic:** palma **abajo** = girar a la **derecha**; palma **arriba** = girar a la **izquierda**. Gira **sin parar mientras se mantiene** la postura.
  - Dedo apuntando adelante: el guerrero avanza.

## Estado

| Requisito | Estado |
|---|---|
| Escaneo y malla visible | ✅ Funciona (también como APK) |
| Colisiones con lo real (EffectMesh Colliders) | ✅ |
| Dado que se agarra con la mano, se lanza y choca | ✅ Probado en gafas |
| Guerrero en la escena con animación de reposo | ✅ Probado en gafas |
| Leer el número del dado (`DiceReader.cs`) | ✅ Probado en gafas, los números coinciden |
| NavMesh sobre las mesas (`SceneNavigation`) | ✅ Se ven los tableros en azul |
| Guerrero colocado sobre la mesa al empezar (`PlaceOnTable.cs`) | ✅ Probado en gafas |
| Guerrero caminando y girando (`WarriorController.cs`, con teclado de prueba) | ✅ Probado en gafas |
| Gesto pulgar arriba → traer el dado a la mano (`ThumbsUpPose` + `DiceReturn.cs`) | ✅ Probado en gafas |
| Gesto apuntar → avanzar mientras se mantiene (`ApuntarPose` + forma `Apuntar`) | ✅ Probado en gafas |
| Gestos girar: palma abajo → derecha, palma arriba → izquierda, continuo (`PalmaAbajoPose`, `PalmaArribaPose`) | ✅ Probado en gafas |
| Gesto karate chop → atacar (`PalmaPose` + `PalmSwipe` → `WarriorController.Atacar()`) | ✅ Probado en gafas |
| **Todos los gestos del enunciado** | ✅ |
| Prefab del esqueleto (`Assets/Enemigos/Esqueleto` + `Skeleton_Animator`) | ✅ Revisado |
| Invocar N esqueletos con el dado (`SkeletonSpawner.cs`) | ✅ Probado en gafas (aparecen sobre la mesa) |
| IA de los esqueletos + vida (`SkeletonAI.cs`, `Vida.cs`) | ✅ Probado en gafas (persiguen, atacan, la vida baja) |
| Ataque del guerrero hace daño (`AtaqueGuerrero.cs`) | ✅ Probado en gafas (esqueletos mueren con 3 golpes) |
| Nueva ronda al morir todos (el spawner vuelve a aceptar el dado) | ✅ (ya funciona por `soloSiNoQuedan`) |
| GameManager: victoria / derrota / reinicio + textos flotantes (vida, ronda) | ✅ Probado |
| Menú con puño izquierdo: color, tamaño, gravedad, malla, oclusión (`MenuDado.cs`) | ✅ Probado en gafas |
| Oclusión: el dado no se ve debajo de la mesa (shader propio `Oclusor`) | ✅ Probado en gafas |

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
- **Qué produce:** `Debug.Log("Dado: X")` + evento **`OnDiceResult(int)`**, para conectarlo al GameManager y a los esqueletos. También guarda el número en la propiedad `UltimoResultado`.
- **Ver los resultados:** en la Console, escribir **`Dado`** en el buscador u ocultar los avisos (⚠). Hay más de 999 avisos `MRUK EnableWorldLock…` que son normales pero tapan todo.
- **Si la malla no carga,** el dado se queda kinematic y no da resultado.
- **Solo cuenta si el dado ha estado en la mano** (`soloTrasAgarrar` ✅, añadido 11-dic). Antes, la caída inicial del dado al cargar la malla contaba como tirada e invocaba esqueletos.
  - El kinematic del principio (esperando la malla) **no** cuenta como agarrar: solo cuenta el kinematic que pone el Grabbable **después** de que el dado haya tenido física.
  - Tras cada resultado hay que volver a cogerlo.
  - Si se trae con el pulgar arriba y se cae sin cogerlo, no cuenta.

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
- En la escena:
  - **Scale 0.1** (miniatura). La posición inicial en el editor da igual: al empezar se coloca solo sobre una mesa.
  - Animator con `Knight_Animator`.
  - **Nav Mesh Agent** **desactivado** en el editor (lo activa `PlaceOnTable`). Valores: Speed 0.15, Angular Speed 360, Acceleration 1, Stopping Distance 0.02, Radius 0.03, Height 0.2.
    - Si se deja activado, da "Failed to create agent… not close enough to the NavMesh", porque al empezar todavía no hay NavMesh.
  - Componente **Place On Table** (radio de búsqueda 0.5).
  - Componente **Warrior Controller** (ver más abajo).
- `Knight_Animator` tiene tres estados, **sin transiciones ni parámetros**: el script cambia de uno a otro con `CrossFade`.
  - `WK_heavy_infantry_08_attack_B` (ataque)
  - `WK_heavy_infantry_05_combat_idle` (por defecto)
  - `WK_heavy_infantry_06_combat_walk`
- La escena de demostración `sample_scene/ToonRTS__SampleScene.unity` **no debe ir en Build Settings**.
- La luz es necesaria aunque sea realidad aumentada: el passthrough no ilumina los objetos virtuales con URP/Lit.

### NavMesh sobre las mesas: objeto `SceneNavigation` (componente Scene Navigation de MRUK)
- Primero se probó con FLOOR y un agente de tamaño humano (radio 0.3, altura 1.8). Resultado: el aula tiene **8 mesas (TABLE)** y **2 pantallas (SCREEN)** escaneadas, y el NavMesh solo cubría trozos de pasillo. Por eso se cambió a "modo mesa".
- Configuración actual:

  | Campo | Valor |
  |---|---|
  | Build On Scene Loaded | Current Room Only |
  | Use Scene Data | ✅ |
  | Custom Agent | ✅ |
  | **Navigable Surfaces** | **TABLE** (MRUK usa el tablero de arriba) |
  | **Scene Obstacles** | **OTHER, SCREEN, LAMP, PLANT** (valor 7296) |
  | Agent Radius / Height / Climb / Max Slope | **0.03 / 0.2 / 0.01** / 5.5 |
  | Layers | Default |
  | **Agents** | el Nav Mesh Agent del caballero (MRUK le asigna el tipo de agente) |
  | **On Nav Mesh Initialized** | `ToonRTS_demo_Knight` → `PlaceOnTable.Colocar()` (Runtime Only) |

- **Nunca** poner en Scene Obstacles la misma etiqueta que en Navigable Surfaces, porque se agujerearía a sí misma. Tampoco GLOBAL_MESH.
- Cada mesa es una isla: los personajes **no pasan de una mesa a otra** salvo que estén juntas y a la misma altura.
- El NavMesh **solo se ve en el Editor** durante el Play:
  - en la Scene view, overlay **AI Navigation → Show NavMesh** (tecla **`** sobre la Scene view para el menú de overlays);
  - ocultar el wireframe con el 👁 de `EffectMesh` en la Hierarchy;
  - vista desde arriba con el cono verde del gizmo.
- Si hace falta más detalle en un NavMesh tan pequeño: Override Voxel Size (no ha hecho falta).

### Colocar el guerrero sobre una mesa: `Assets/Scripts/PlaceOnTable.cs` (componente en el caballero)
- Función pública **`Colocar()`**, llamada por el evento *On Nav Mesh Initialized* de `SceneNavigation`. Se usa ese evento porque así la habitación y el NavMesh ya existen.
- Qué hace:
  1. Busca entre los anchors de la habitación las mesas (TABLE).
  2. Elige la **más cercana delante del jugador** (las de detrás puntúan ×3 la distancia).
  3. Con `NavMesh.SamplePosition` busca el punto del NavMesh más cercano al centro del tablero (radio 0.5).
  4. Mueve el caballero ahí, **activa el NavMeshAgent**, hace `Warp` y lo gira hacia el jugador.
- Guarda la mesa en **`MesaActual`**, para que los esqueletos aparezcan después en la misma mesa.
- Escribe en la Console `Guerrero colocado en la mesa TABLE`, o un aviso si no hay mesas o NavMesh.

### Movimiento del guerrero: `Assets/Scripts/WarriorController.cs` (componente en el caballero)
- Necesita un NavMeshAgent. Hasta que `PlaceOnTable` lo activa sobre la mesa, no hace nada.
- Pone `applyRootMotion = false`: el movimiento lo hace el NavMeshAgent, no la animación.
- **Funciones públicas** (las llamarán los gestos):

  | Función | Qué hace |
  |---|---|
  | `EmpezarAvanzar()` / `PararAvanzar()` | Avanza sin parar: el destino se pone siempre `distanciaPaso` por delante. Al parar, `ResetPath`. |
  | `Avanzar()` | Un solo paso (0.1 m) |
  | `GirarIzquierda()` / `GirarDerecha()` | Gira 45° de forma suave, en 0.25 s (lo usa el teclado A/D) |
  | `EmpezarGirarIzquierda()` / `EmpezarGirarDerecha()` | Empieza a girar sin parar a `velocidadGiro` (90°/s) |
  | `PararGirarIzquierda()` / `PararGirarDerecha()` | Para el giro, **solo si es de ese lado**. Así, al cambiar de palma arriba a abajo, el "parar" de una pose no corta el giro de la otra. |
  | `Atacar()` | Se para y reproduce `attack_B` desde el principio. A los `momentoGolpe` (0.4 s) escribe `Guerrero: ¡golpe!` y lanza el evento **`OnGolpe`** (aquí irá el daño a los esqueletos). Termina a los `duracionAtaque` (1 s). Mientras ataca: no camina, no gira, no cambia de animación e ignora otro `Atacar()`. |

- Propiedad pública **`Atacando`**, para que el combate sepa si está atacando.

- **Borde de la mesa:** el destino pasa por `NavMesh.SamplePosition`, así que el guerrero se para en el borde y no se cae.
- **Animación:** `walk` si la velocidad del agente es mayor de 1 cm/s; si no, `idle`. Los nombres de los estados son configurables en el Inspector.
- **Prueba con teclado** (`tecladoPrueba` ✅): **W** mantener = avanzar, **A/D** = girar, **Espacio** = atacar.
- El archivo está guardado en codificación Windows-1252 (las tildes de los comentarios salen raras en otros editores). No afecta.
  - Hay que **hacer clic en la pestaña Game** para que el teclado llegue al juego.
  - En las gafas sin teclado no hace nada.
- Si el guerrero parece que patina o va lento respecto a la animación, ajustar *Speed* del Nav Mesh Agent (ahora 0.15).

### Gestos (Interaction SDK): cómo se monta uno
- **Poses ya hechas** en Project → **Packages → Meta XR Interaction SDK *Essentials*** → Runtime → Sample → Prefabs → **HandPose**. Ojo: no es el paquete "Meta XR Interaction SDK" sin *Essentials*.
  - Disponibles: `ThumbsUpPose`, `ThumbsDownPose`, `StopPose`, `PaperPose`, `RockPose`, `ScissorsPose`, `LPose`.
  - No hay pose de **apuntar**: hay que crearla.
  - También se encuentran con el buscador del Project, eligiendo *All* o *In Packages*.
- Cada pose es **un solo objeto** con estos componentes:
  - Hand Ref
  - Selector Unity Event Wrapper (eventos **When Selected** / **When Unselected**)
  - Active State Selector
  - Active State Group (AND)
  - Shape Recognizer Active State (forma de los dedos)
  - Transform Recognizer Active State (orientación de la mano)
- **Conexión a la mano derecha.** Todo debe ser de la **misma mano**; si se mezclan, el gesto casi nunca se detecta:

  | Campo | Arrastrar |
  |---|---|
  | Hand Ref → **Hand** | `ComprehensiveInteractorsRight` (la mano está en ese objeto) |
  | Shape Recognizer → **Finger Feature State Provider** | `Features` **debajo de `ComprehensiveInteractorsRight`** |
  | Transform Recognizer → **Transform Feature State Provider** | ese mismo `Features` (Right) |

  Ruta: `[BuildingBlock] Camera Rig` → … → `ComprehensiveInteractorsRight` → `Features`. Hay otro `Features` bajo `…Left`, que es el de la mano izquierda.
- **Acción:** *When Selected* → **+** → arrastrar el objeto → elegir la función (Runtime Only).
- Para probar un gesto nuevo, se puede conectar primero a `WarriorController.Avanzar()` (el guerrero da un paso, se ve enseguida) y luego cambiarlo a su función real.

### Pulgar arriba → traer el dado: `ThumbsUpPose` + `Assets/Scripts/DiceReturn.cs` (componente en el dado)
- `ThumbsUpPose` está en la raíz de la escena, conectado a la mano derecha como en la tabla anterior.
  - *When Selected* → dado → **`DiceReturn.TraerALaMano()`**.
- **`DiceReturn`:**
  - campo **Mano** = `RightHandAnchor` (en `[BuildingBlock] Camera Rig` → `TrackingSpace`);
  - **Altura Sobre Mano** = 0.12 m.
- **Qué hace:** pone el dado 12 cm sobre la mano, le quita la velocidad (solo si no es kinematic) y lo deja caer en la mano.
  - **No toca el kinematic**, para no romper la espera de la malla ni el Grabbable (que, al soltar, devuelve el kinematic al estado previo).
- Si se cae de la mano antes de cogerlo, alternativa: dejarlo flotando junto a la mano hasta agarrarlo.

### Apuntar → avanzar: `ApuntarPose` + forma `Assets/Gestos/Apuntar.asset`
- **Forma nueva** creada en `Assets/Gestos/` con clic derecho → *Create → Meta → Interaction SDK → Pose Detection → Shape*.

  | Dedo | Regla |
  |---|---|
  | Pulgar | **sin regla** (al apuntar suele quedar relajado; con "Closed" el gesto fallaba a ratos) |
  | Índice | Curl **Is Open** |
  | Medio, anular, meñique | Curl **Is Closed** |

  - En el Inspector de una forma, cada dedo tiene un desplegable (Curl, Flexion…) para elegir qué rasgos se comprueban. **Para quitar una regla se desmarca ahí** (o *Nothing*); no hay botón −.
- **`ApuntarPose`** = duplicado (Ctrl + D) de `ThumbsUpPose`, así que ya viene conectado a la mano derecha.
  - Shape Recognizer → **Shapes** = solo `Apuntar`.
  - Active State Group → **Active States** = solo el Shape Recognizer. Se quitó el Transform Recognizer (Wrist Up): da igual la orientación de la mano. El componente sigue ahí, pero no influye.
  - *When Selected* → caballero → **`WarriorController.EmpezarAvanzar()`**
  - *When Unselected* → caballero → **`WarriorController.PararAvanzar()`**
  - Así el guerrero camina **mientras** se mantiene el gesto.
- **Al duplicar una pose, revisar los eventos:** se copian de la original (por ejemplo, seguía apuntando a `DiceReturn`).

### Girar con la palma: `PalmaAbajoPose` y `PalmaArribaPose`
- Se probó primero un **swipe** (golpe lateral rápido, tipo bofetada), detectado con `PalmSwipe.cs` por velocidad. Había que golpear muy fuerte, así que se cambió a **posturas fijas de la palma**, usando las orientaciones del SDK.
- **`PalmaAbajoPose`** = duplicado de `ApuntarPose`:
  - Shapes = **`FingersFlexionAllOpen`** + **`FingersAllNotClosed`** (las de `PaperPose` del SDK, en *Essentials → Runtime → Sample → Poses → Shapes*).
  - Transform Recognizer → Transform Feature Configs = **Palm Down**, Is True.
  - **Active States = 2:** Shape + Transform Recognizer. El Element 1 se rellena **arrastrando el título del componente** Transform Recognizer Active State hasta el hueco.
  - When Selected → caballero → `EmpezarGirarDerecha()`. When Unselected → `PararGirarDerecha()`.
- **`PalmaArribaPose`** = duplicado de `PalmaAbajoPose`, con **Palm Up**.
  - When Selected → `EmpezarGirarIzquierda()`. When Unselected → `PararGirarIzquierda()`.
- Orientaciones disponibles en el SDK: WristUp/Down, PalmDown/Up, PalmTowardsFace/AwayFromFace, FingersUp/Down, PinchClear. **No hay "palma a la izquierda/derecha".**

### Karate chop → atacar: `PalmaPose` + `Assets/Scripts/PalmSwipe.cs`
- **`PalmaPose`:**
  - Shapes = `FingersFlexionAllOpen` + `FingersAllNotClosed`, **sin orientación**.
  - When Selected → `PalmSwipe.PalmaAbierta()`; When Unselected → `PalmSwipe.PalmaCerrada()`.
- **`PalmSwipe`** (componente en `PalmaPose`): mide la velocidad de `RightHandAnchor` mientras la mano está abierta.
  - Eventos **On Golpe Izquierda / Derecha / Abajo**. Izquierda y derecha están **vacíos** (ya no se usan para girar).
  - **On Golpe Abajo** → caballero → **`WarriorController.Atacar()`**.
  - **Velocidad Minima = 0.8 m/s.** Cuanto más bajo, más sensible: 1.2 obliga a golpear fuerte y 0.5 puede atacar sin querer.
  - Espera de 0.6 s tras un golpe; ignora saltos de más de 8 m/s.
  - Escribe `Gesto: golpe …` en la Console.

## Plan (orden propuesto)
1. ~~Colocar el guerrero y probarlo en las gafas~~ ✅ → hacer un **commit**, que debe incluir `Toon_RTS_demo/`.
2. ~~**Leer el número del dado**~~ ✅ (`DiceReader.cs`). Pendiente más adelante: mostrar el número en un texto flotante.
3. **NavMesh y movimiento**
   - ~~NavMesh sobre las mesas (`SceneNavigation`)~~ ✅
   - ~~Guerrero colocado sobre la mesa (`PlaceOnTable`)~~ ✅
   - ~~Guerrero caminando y girando (`WarriorController`)~~ ✅
   - Los esqueletos usarán este mismo NavMesh y aparecerán en `MesaActual`.
   - Pendiente comprobar: si el tamaño del caballero gusta. Si se cambia mucho, ajustar también Agent Radius y Height.
4. ~~**Gestos** con Interaction SDK~~ ✅ (todos). Ver arriba "Gestos: cómo se monta uno".

   | Gesto | Llama a | Estado |
   |---|---|---|
   | Pulgar arriba | `DiceReturn.TraerALaMano()` | ✅ |
   | Dedo apuntando adelante (mantener) | *When Selected* → `WarriorController.EmpezarAvanzar()`; *When Unselected* → `PararAvanzar()` | ✅ |
   | Palma arriba (mantener) | `EmpezarGirarIzquierda()` / `PararGirarIzquierda()` | ✅ |
   | Palma abajo (mantener) | `EmpezarGirarDerecha()` / `PararGirarDerecha()` | ✅ |
   | Karate chop | `PalmSwipe` On Golpe Abajo → `WarriorController.Atacar()` | ✅ |

5. ~~**Esqueletos**~~ ✅
   - **Modelo:** `Assets/Toon_RTS/unded_Demo/` (Toon RTS Undead demo).
     - `model/UD_demo_character.FBX` con rig **Humanoid** y prefab `prefab/UD_demo_character.prefab`.
     - El prefab tiene Animator **sin controller** y **Apply Root Motion activado**: se controlará desde un script.
     - Material `Undead_RTS_units_demo` con **URP/Lit** ✅.
     - Animaciones (Humanoid): `UD_infantry_05_combat_idle` (bucle), `UD_infantry_06_combat_walk` (bucle) y `UD_infantry_07_attack_A` (una vez).
     - **No hay animación de morir ni de recibir daño:** la muerte se simulará (caerse, hundirse o encogerse).
     - La escena `demo_scene/ToonRTS_Undead_demo_scene.unity` **no va en Build Settings**.
   - ~~**5a. Prefab del esqueleto**~~ ✅ (revisado):
     - `Assets/Enemigos/Esqueleto.prefab` = **Prefab Variant** de `UD_demo_character`, para no tocar los archivos del paquete.
       - Scale **0.1**.
       - Animator: Controller = `Skeleton_Animator`, **Apply Root Motion desmarcado**.
       - **Nav Mesh Agent desactivado** (lo activa el spawner): Speed 0.1, Angular 360, Accel 1, Stopping 0.04, Radius 0.03, Height 0.2.
       - **No se pone en la escena**: lo crea el spawner.
     - `Assets/Enemigos/Skeleton_Animator.controller`: `UD_infantry_05_combat_idle` (**por defecto**), `UD_infantry_06_combat_walk` y `UD_infantry_07_attack_A`, **sin transiciones**, igual que el caballero.
   - ~~**5b. `Assets/Scripts/SkeletonSpawner.cs`**~~ ✅ (creado por Claude y probado en gafas):
     - Función **`Invocar(int cantidad)`**, conectada a *Dice Reader → On Dice Result* como **Dynamic int**.
     - Busca puntos al azar del tablero de `PlaceOnTable.MesaActual` (`PlaneRect`, en coordenadas locales X/Y de la mesa) que:
       - estén en el NavMesh (`SamplePosition`, radio 0.05);
       - queden a **≥ 0.15 m del guerrero**;
       - queden a **≥ 0.06 m entre esqueletos**;
       - hasta 40 intentos por esqueleto.
     - Crea cada esqueleto **mirando al guerrero** y **copia el `agentTypeID` del agente del caballero**: los agentes creados en tiempo de juego no reciben el tipo de agente de `SceneNavigation`. Luego activa el agente y hace `Warp`.
     - **Una ronda cada vez** (`soloSiNoQuedan`): si quedan vivos, no invoca más. Lista pública **`Vivos`**.
     - **Prueba con teclado:** las teclas **1-6** invocan esa cantidad.
     - Mensajes en la Console: `Spawner: invocados X de N esqueletos`.
     - **Montaje en la escena:** objeto vacío `SkeletonSpawner` con el componente.
       - Prefab Esqueleto = `Esqueleto`
       - Colocador Guerrero = caballero
       - Agente Guerrero = caballero
     - **Montado en la escena por Claude editando el YAML de `SampleScene.unity`** (11-dic): objeto `SkeletonSpawner` (IDs 999000001-3) y la conexión *Dice Reader → On Dice Result → `SkeletonSpawner.Invocar`* (dinámico). El `.meta` del script se creó a mano (guid `91a6805a…`). Unity tiene que recargar la escena (**Reload**) cuando se edita así.
     - **Mesa pequeña:** con 4 en el dado salieron 3 (no había hueco para más). Si pasa, bajar en el Inspector *Distancia Minima Guerrero* a 0.10, *Separacion* a 0.04 y subir *Intentos* a 100. Si no basta, añadir una segunda pasada más permisiva.
     - Si no se ve algún esqueleto, puede estar detrás del caballero o del monitor: mirar `Esqueleto(Clone)` en la Hierarchy durante el Play.
   - ~~**5c. IA + vida**~~ ✅ (scripts creados por Claude, componentes montados editando el YAML; probado en gafas, 11-dic):
     - **`Assets/Scripts/Vida.cs`** (caballero y esqueletos):
       - `vidaMaxima`, `RecibirDanio(int)`, `Curar()`, `VidaActual`, `Muerto`; eventos `OnDanio(int)` / `OnMuerte`.
       - Muerte simulada (no hay animación): desactiva los componentes de `desactivarAlMorir`, el NavMeshAgent y el Animator, y cae hacia atrás (−90° en X, 0.5 s). Si `destruirAlMorir`: espera 1 s, se encoge y se destruye.
       - Console: `nombre: -X de vida (a/b)`.
     - **`Assets/Scripts/SkeletonAI.cs`** (en el prefab, requiere NavMeshAgent):
       - busca el `WarriorController` y su `Vida`; camina hacia él (`SetDestination`);
       - a **≤ 0.08 m** se para, lo mira y ataca con `attack_A` cada **1.5 s**; a los **0.4 s** quita **1** de vida si sigue cerca (× 1.5) y los dos están vivos;
       - si el caballero muere, se queda en idle.
     - **Configuración:**
       - Caballero → Vida: máx. **20**, `destruirAlMorir` **desmarcado**, desactivar al morir = **Warrior Controller** (deja de responder a gestos).
       - Prefab `Esqueleto` → Vida: máx. **3**, `destruirAlMorir` ✅, desactivar al morir = **Skeleton AI**; + componente Skeleton AI con valores por defecto.
     - IDs añadidos: caballero Vida `1566603670`; prefab Vida `7310000000000000001`, SkeletonAI `7310000000000000002`. Guids: Vida `7e6f8802…`, SkeletonAI `232a64d1…`.
6. **Combate y bucle de juego:**
   - ~~Vida compartida, IA de esqueleto~~ ✅ (ver 5c).
   - ~~**Ataque del guerrero**~~ ✅ **`Assets/Scripts/AtaqueGuerrero.cs`** (en el caballero, creado por Claude):
     - `Golpear()` conectado a *Warrior Controller → On Golpe* (ID `1566603671`, guid `5b1c7e0a…`).
     - Quita **1** de vida a cada `Vida` (que no sea él mismo) a **≤ 0.12 m** y dentro de **90°** delante. Console: `Golpe: X esqueletos alcanzados`.
     - Ajustable en el Inspector: Alcance, Angulo, Danio.
   - ~~Nueva ronda~~ ✅: al morir todos, el spawner limpia `Vivos` y la siguiente tirada invoca otra ronda.
   - ~~**GameManager**~~ ✅ **`Assets/Scripts/GameManager.cs`** (objeto `GameManager` en la escena, IDs 999000004-6, guid `3c8e1d2f…`; creado por Claude):
     - Referencias: Vida del caballero, su PlaceOnTable y el SkeletonSpawner.
     - Fases: **EsperandoDado** ("Tira el dado") → **Combate** ("Ronda N · Esqueletos: X") → **Victoria** ("¡Ronda N ganada! Tira el dado"; la siguiente tirada empieza la ronda N+1) / **Derrota** ("Has perdido. Tira el dado para volver a empezar").
     - Se engancha solo a `DiceReader.OnDiceResult` por código (`AddListener`), sin conexión en el Inspector.
     - Al perder desactiva el spawner (`Invocar` no hace nada si está desactivado). La siguiente tirada llama a `Reiniciar()`: `spawner.BorrarTodos()`, `Vida.Revivir()`, `PlaceOnTable.Colocar()`, ronda 0, y luego invoca la ronda 1 con ese número. Tecla **R** = reiniciar (prueba).
     - **Textos flotantes** (TextMeshPro 3D creados por código): estado (blanco) y "Vida X/20" (rojo) encima del caballero, siguiéndolo y mirando a la cámara. Ajustables: *Altura Vida/Estado* (0.26/0.31 m), *Tamano Vida/Estado* (0.18/0.22).
   - Añadido a `Vida.cs`: **`Revivir()`** (vida al máximo, de pie, reactiva componentes y Animator). Añadido a `SkeletonSpawner.cs`: **`BorrarTodos()`** y no invocar si está desactivado.
7. ~~**Menú**~~ ✅ **`Assets/Scripts/MenuDado.cs`** (en el objeto `Menu`; creado por Claude, 11-dic):
   - **Decisiones del usuario:** se abre con el **puño de la mano izquierda** (la derecha se cierra al coger el dado y entre gestos) y **otro puño lo cierra**. Los botones se pulsan con el índice derecho.
   - **Escena:**
     - `EventSystem` con *Event System* + **Pointable Canvas Module** (sin él los botones no reciben el dedo).
     - `Menu` (Menu Dado) → hijo `EmptyUIBackplateWithCanvas` (UISet del SDK; tiene PokeInteractable + PointableCanvas). *Panel* = esa instancia de la escena (**no** el archivo del Project), *Contenedor Botones* = su hijo `UIBackplate` (Vertical Layout Group, 500×500 px).
     - **`PunoIzquierdoPose`**: instancia de `RockPose` conectada a la **mano izquierda** (Hand = `ComprehensiveInteractorsLeft`, Finger/Transform Provider = su `Features`), *Active States* = solo el Shape (vale el puño en cualquier orientación), *When Selected* → `MenuDado.Alternar`. Montada por Claude editando el YAML (PrefabInstance 999000007; referencias "stripped" 1082909552-55).
   - **Funciones:** `Alternar()` / `Abrir()` (40 cm delante de los ojos, 10 cm más bajo, mirando al jugador) / `Cerrar()`; `SiguienteColor()` (Original, Rojo, Verde, Amarillo, Morado; cambia `_BaseColor`); `MasGrande()` / `MasPequeno()` (×0.7, ×1, ×1.5 del tamaño original); `AlternarGravedad()` (`useGravity` del dado; sin gravedad el dado se para y no da número); `AlternarMalla()` (`EffectMesh.HideMesh`; las colisiones siguen); `AlternarOclusion()`.
   - **Botones creados por código** al empezar dentro de *Contenedor Botones*: Color, etiqueta Tamaño, Más grande, Más pequeño, Gravedad, Malla, Oclusión (452×58 px, texto 32). Se eligió así porque montar botones de interfaz editando el YAML es frágil. **Alternativa:** vaciar *Contenedor Botones* y poner botones normales (`PrimaryButton_IconAndLabel_UnityUIButton`) dentro de `UIBackplate` con *On Click* → funciones de `MenuDado`.
   - Tecla **M** = abrir/cerrar (prueba en el Editor).
   - **Oclusión:**
     - Al activarla por primera vez, crea un hijo `Oclusor` en cada objeto del EffectMesh con la misma malla y el material de oclusión (instancia con `renderQueue` 1999). Luego solo lo activa/desactiva.
     - El material **`InvisibleOccluder` de MRUK NO funcionó** en este proyecto (el dado se veía a través). Se creó uno propio: **`Assets/Shaders/Oclusor.shader`** (`BatallAR/Oclusor`: ColorMask 0, ZWrite On, cola Geometry-1, pases UniversalForward + DepthOnly, compatible con estéreo) y **`Assets/Shaders/Oclusor.mat`** → asignado en *Material Oclusion*. ✅ Funciona.
     - Casilla de diagnóstico **Ver Oclusor** (desmarcada): si se marca antes de activar la oclusión, pinta la malla de oclusión en rojo semitransparente.
   - Estado inicial: el EffectMesh tiene *Hide Mesh* marcado en la escena (empieza "Malla: No"); oclusión apagada.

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
- **Cierre de Unity al parar el Play (11-dic):** fallo dentro del plugin de Meta/OpenXR al cerrar la sesión de Link (`ovrp_UnityOpenXR_OnInstanceDestroy`), no de nuestros scripts. Para evitarlo: parar el Play desde Unity **antes** de quitarse las gafas y con Link estable. Unity crea `Assets/_Recovery/` al reabrir: comparar con la escena guardada y borrar esa carpeta (no subirla a git). Los informes están en `%LOCALAPPDATA%\Temp\Unity\Editor\Crashes` y el log anterior en `Logs/Editor-prev.log`.
- **Pendientes menores:** mostrar el número del dado en un texto flotante; cambiar el nombre del paquete.
