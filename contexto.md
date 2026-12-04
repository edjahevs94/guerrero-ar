# Contexto del proyecto guerreroar (4 de diciembre de 2026)

## El proyecto
- **Unity 6000.5.0f1**, URP, proyecto de realidad mixta para **Meta Quest 3**.
- Paquetes principales: Meta MR Utility Kit (MRUK) 210, Meta Interaction SDK 210, OpenXR + Meta XR Feature, AR Foundation 6.5.
- Escena principal: `Assets/Scenes/SampleScene.unity`.
  - `[BuildingBlock] Camera Rig` (OVRManager, Tracking Origin = Floor Level)
  - `[BuildingBlock] Passthrough`
  - `[BuildingBlock] MR Utility Kit` (Data Source = Device With Prefab Fallback)
  - `[BuildingBlock] EffectMesh - Global Mesh`
  - `OVRComprehensiveInteractionRig` (manos y mandos que pueden agarrar)
  - Dado `Dice_d6_Plastic Glossy Pure blue` (asset `Assets/Dice_6`)

## Problema 1: la malla de la habitación no se veía

### Causas encontradas
1. **Material equivocado.** El EffectMesh tenía un material de manos (`Unity_Hand_HDR…` / `Interactables 2`) en lugar de `Wireframe`. **Arreglado:** ahora usa `Wireframe.mat`, del paquete MRUK.
2. **El EffectMesh solo dibuja `GLOBAL_MESH`**, es decir, el escaneo 3D real. Las habitaciones de ejemplo de MRUK no tienen ese escaneo. Si MRUK carga una habitación de ejemplo (`Loading prefab room N` en el log), no se ve nada.
3. **Como APK, el Quest de la escuela bloquea los escaneos.** El log del visor (`adb logcat`) muestra:
   ```
   RPC not allowed for discoverSpacesV2 due to ERROR_PACKAGE_UNTRUSTED(-10035)
   ```
   El visor está gestionado por la escuela y trata las apps instaladas por APK como "no de confianza". Pasa en **todos los proyectos**, no es un fallo del proyecto. El permiso `USE_SCENE` sí está declarado y concedido.
4. **En el Editor, MRUK se rinde si las gafas no están listas.** Si se da a Play sin gafas puestas o sin Link, sale `XR_ERROR_FORM_FACTOR_UNAVAILABLE`, o `Anchor discovery did not finish within 5000 ms`, y MRUK carga una habitación de ejemplo.

### Cómo se ve la malla ahora (confirmado)
- Probar desde el **Editor con Meta Horizon Link**.
- En la app Meta Horizon Link del PC → *Settings → Developer*, activados: **Passthrough over Meta Horizon Link** y **Spatial Data over Meta Horizon Link**.
- Orden importante: **gafas puestas → entrar en Link → Ctrl + P en Unity.**
- Log correcto: `Found 1 room V1 anchors` y `Finished BVH worker thread for global mesh`.

### Para que funcione como APK
Hace falta una de estas dos cosas:
- que el **administrador de la escuela** permita la app en el visor gestionado, o
- un **Quest 3 / 3S propio**, vinculado a la cuenta de desarrollador.

La cuenta de desarrollador de Meta ya está **verificada** y tiene un equipo creado.

## Problema 2: interactuar con un dado (solo manos)

### Hecho y guardado en la escena
- Dado en la posición **(0, 1, 0.4)**, escala 0.08 (unos 11 cm).
- **Interaction SDK → Add OVR Comprehensive Interaction Rig**: rig de manos y mandos.
- **Interaction SDK → Add Grab Interaction** sobre el dado: `ISDK_HandGrabInteraction` + `Grabbable` + `Rigidbody`.
- Rigidbody: **Use Gravity ✅, Is Kinematic ❌**, para que el dado caiga y se pueda lanzar.
- OVRManager: **Hand Tracking Support = Controllers And Hands**.
- EffectMesh: **Colliders ✅**, para que el dado choque con la habitación escaneada.

### Pendiente o posible problema
- Si el dado **atraviesa el suelo al empezar** es porque cae antes de que cargue la malla. Solución:
  1. Rigidbody **Is Kinematic ✅**.
  2. En *Effect Mesh Event → On Global Mesh Load Complete*, añadir el dado → `Rigidbody.isKinematic` = desmarcado.
- Falta probarlo en las gafas.

## Subir a GitHub (pendiente)
- El proyecto **todavía no es un repositorio git**.
- Hay que crear un **`.gitignore` para Unity antes del primer push**.
  - No subir: `Library/` (unos 14 GB), `Temp/`, `Logs/`, `UserSettings/`, `*.apk` (unos 82 MB), `*_BurstDebugInformation_DoNotShip/`, `*.csproj`, `*.sln`.
  - Sí subir: `Assets/` (con los `.meta`), `Packages/` y `ProjectSettings/`.
- En `Assets/` no hay archivos de más de 50 MB.

## Herramientas útiles para diagnosticar
- Log del Editor: `Logs/Editor.log`. Buscar `MRUK Shared:` y `Loading prefab room`.
- Log del visor:
  ```
  "C:\Program Files\Unity\Hub\Editor\6000.5.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" logcat
  ```
  Buscar `MRUK` y `PACKAGE_UNTRUSTED`.
- Nombre del paquete de la app: `com.DefaultCompany.VRTemplate`. Es el de la plantilla; conviene cambiarlo por uno propio.

## Preferencia de trabajo
- **No modificar nada del proyecto sin avisar antes.** Diagnosticar leyendo archivos y logs, proponer el cambio y dejar que el usuario lo haga o lo apruebe.
