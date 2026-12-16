# Informe de la práctica: Uso de componentes en Unity3D (Parte 2)

**Asignatura:** Interfaces Inteligentes, 2025-2026
**Grado:** Ingeniería Informática
**Bloque:** Interfaces Multimodales
**Autor:** Isaac Domínguez Fajardo

---

## 1. Objetivo

Utilizar los sensores del teléfono móvil (acelerómetro, brújula, GPS y el resto de sensores disponibles) en proyectos de Unity3D, accediendo a ellos mediante el nuevo **Input System**. La práctica se divide en dos partes:

1. Una aplicación que muestra en pantalla los valores de todos los sensores disponibles en el móvil, con mediciones en dos lugares distintos.
2. Una APK de Android en la que un personaje animado reacciona a la brújula, al acelerómetro, al GPS y a la pantalla táctil.

## 2. Entorno de trabajo

| Elemento | Detalle |
|---|---|
| Motor | Unity3D _(versión)_ |
| Paquete | Input System (con *Active Input Handling = Both*) |
| Plataforma | Android (APK) |
| Dispositivo de prueba | _(modelo del móvil)_ |
| UI | TextMeshPro |

Los sensores son `InputDevice` deshabilitados por defecto, por lo que hay que activarlos con `InputSystem.EnableDevice()` antes de leer sus datos. La brújula y el GPS se usan a través de la API clásica (`Input.compass` e `Input.location`), de ahí que sea necesario el modo *Both* en Player Settings.

---

## 3. Ejercicio 1: Monitor de sensores

### 3.1. Descripción

Se ha creado una escena con un componente de texto (`TextMeshProUGUI`) y un script, `SensorMonitor`, que recorre todos los dispositivos del Input System, habilita los que son sensores y muestra sus valores en la UI en tiempo real.

### 3.2. Funcionamiento del script

**Activación (`OnEnable`)**
- Se recorre `InputSystem.devices` y se habilita con `InputSystem.EnableDevice()` cada dispositivo que sea de tipo `Sensor`.
- Se inicia el servicio de localización con `Input.location.Start()` y se activa la brújula con `Input.compass.enabled = true`.

**Desactivación (`OnDisable`)**
- Se deshabilitan los sensores que estén activos con `InputSystem.DisableDevice()` para no gastar batería.

**Lectura (`Update`)**

En cada fotograma se construye un `StringBuilder` con los valores de cada sensor. Solo se muestra un sensor si existe en el dispositivo (`current != null`) y está habilitado (`enabled`). De esta forma la aplicación se adapta a cualquier móvil sin errores, mostrando únicamente lo que tiene.

| Sensor | Dato mostrado | Unidad |
|---|---|---|
| `Accelerometer` | aceleración (x, y, z) | g / m/s² |
| `Gyroscope` | velocidad angular | rad/s |
| `GravitySensor` | vector de gravedad | m/s² |
| `AttitudeSensor` | orientación (ángulos de Euler) | grados |
| `LinearAccelerationSensor` | aceleración sin gravedad | m/s² |
| `MagneticFieldSensor` | campo magnético | µT |
| `LightSensor` | luz ambiental | lux |
| `PressureSensor` | presión atmosférica | hPa |
| `ProximitySensor` | distancia | cm |
| `HumiditySensor` | humedad relativa | % |
| `AmbientTemperatureSensor` | temperatura ambiente | °C |
| `StepCounter` | pasos | nº |
| Brújula | `Input.compass.trueHeading` | grados |
| GPS | `Input.location.lastData` (latitud y longitud) | grados |

En el caso del GPS, si el servicio no está en estado `Running`, se muestra su estado (`Initializing`, `Stopped`, `Failed`...) para facilitar la depuración.

### 3.3. Capturas

| Laboratorio | Jardín de la ESIT |
|---|---|
| ![Sensores en el laboratorio](medi/1.jpg) | ![Sensores en el jardín de la ESIT](medi/2.jpg) |


### 3.4. Mediciones

Medidas tomadas con el móvil en reposo en cada lugar.

| Sensor | Laboratorio | Jardín de la ESIT |
|---|---|---|
| Accelerometer | | |
| Gyroscope | | |
| Gravity | | |
| Attitude | | |
| LinearAccel | | |
| MagneticField (µT) | | |
| Light (lux) | | |
| Pressure (hPa) | | |
| Proximity (cm) | | |
| Humidity (%) | | |
| Temperature (°C) | | |
| Steps | | |
| Compass TrueHeading (°) | | |
| GPS (lat, lon) | | |

> Rellenar con los valores de las capturas. Los sensores que el móvil no tenga no aparecen en pantalla (ver 3.2), y se pueden marcar como "no disponible".

### 3.5. Análisis de los resultados

- **Luz:** diferencia en lux entre interior (iluminación artificial) y exterior (luz natural), que suele ser de uno o más órdenes de magnitud.
- **Campo magnético:** en interior puede alterarse por estructuras metálicas y aparatos eléctricos; en el jardín suele ser más estable.
- **GPS:** el interior del laboratorio puede tardar más en dar posición o ser menos preciso que el jardín.
- **Presión y temperatura:** pequeñas diferencias entre ambos sitios.
- **Acelerómetro y gravedad:** con el móvil en reposo deben coincidir con el valor de la gravedad (aprox. 9,8 m/s² o 1 g, según la unidad) repartida entre los ejes según la inclinación.

### 3.6. Observaciones

- Los valores de los sensores solo son reales en el móvil. Al probar en el editor del ordenador, la mayoría no devuelve datos o devuelve datos no realistas.
- El script de este ejercicio inicia el GPS con `Input.location.Start()` pero no solicita el permiso en ejecución. En Android el permiso de ubicación debe estar concedido (por ejemplo, desde los ajustes de la aplicación) para que aparezcan las coordenadas.

---

## 4. Ejercicio 2: Personaje controlado por sensores

### 4.1. Descripción

Se ha creado una APK en la que el personaje de la práctica se controla con los sensores del móvil. El script principal es `SensorCharacter`, que se asigna al personaje y gestiona la rotación, el movimiento, el rango de GPS y las acciones puntuales.

### 4.2. Configuración del proyecto

- **Active Input Handling = Both**, porque la brújula y el GPS usan la API clásica y el acelerómetro el Input System.
- **Orientación:** *Default Orientation = Landscape Left*, y además se fuerza por código con `Screen.orientation = ScreenOrientation.LandscapeLeft`.
- **Permisos:** se solicita `FineLocation` en ejecución con `UnityEngine.Android.Permission`.
- **Inicio de servicios:** `Input.compass.enabled = true` e `Input.location.Start(1f, 1f)`. La brújula (`trueHeading`) necesita el GPS activo para funcionar.
- **Cámara:** colocada fuera del personaje, para que se vea cómo gira.

### 4.3. Animator

**Parámetros**

| Parámetro | Tipo | Uso |
|---|---|---|
| `MoveX` | Float | Desplazamiento lateral |
| `MoveZ` | Float | Desplazamiento adelante/atrás |
| `Attack` | Trigger | Ataque al tocar la pantalla |
| `Jump` | Trigger | Salto por golpe vertical |
| `IsDead` | Bool | Muerte al salir del rango |

**Estados**

- **Locomotion:** *Blend Tree* 2D Freeform Directional controlado por `MoveX` y `MoveZ`.

| Animación | MoveX | MoveZ |
|---|---|---|
| Idle | 0 | 0 |
| RunForward | 0 | 1 |
| RunBackward | 0 | -1 |
| RunLeft | -1 | 0 |
| RunRight | 1 | 0 |
| RunForwardLeft | -1 | 1 |
| RunForwardRight | 1 | 1 |

- **Attack** y **Jump:** se activan desde *Any State* con su trigger y vuelven a `Locomotion` al terminar (con *Has Exit Time*).
- **Death:** se activa desde *Any State* con `IsDead = true` y vuelve a `Locomotion` cuando `IsDead = false`.

El uso del Blend Tree evita programar cada animación por separado: al pasar los valores de inclinación a `MoveX` y `MoveZ`, Unity mezcla las animaciones y el personaje muestra Idle cuando ambos valen 0.

### 4.4. Apartados

#### a) Mirar siempre hacia el norte

En cada fotograma se lee `Input.compass.trueHeading` y se calcula la rotación objetivo. Si el usuario gira un ángulo hacia un lado, el personaje gira el mismo ángulo en sentido contrario, de modo que siempre apunta al norte. Se suaviza con `Quaternion.Slerp` para evitar saltos.

```csharp
float heading = Input.compass.trueHeading;
Quaternion target = Quaternion.Euler(0f, -heading + headingOffset, 0f);
transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
```

`headingOffset` compensa el desfase de 90° al usar la orientación horizontal izquierda (`LandscapeLeft`). Su signo (+90 o -90) se ajustó experimentalmente comparando con una brújula real. Mientras el personaje solo se reorienta, `MoveX` y `MoveZ` valen 0 y se muestra Idle.

#### b) Desplazamiento según la inclinación

Se lee `Accelerometer.current.acceleration`. En reposo el acelerómetro mide la gravedad, no 0, por lo que se guarda una **postura neutra** (`baseline`) en la primera lectura y se trabaja con la diferencia respecto a ella.

- **Eje z (adelante/atrás):** se invierte el signo, porque el sistema de ejes del sensor corresponde al punto de vista del dispositivo y no al del personaje.
- **Eje x (izquierda/derecha):** el personaje se desplaza lateralmente sin dejar de mirar al norte.
- **Zona muerta:** si `|valor| < 0,1` se considera 0, para que las pequeñas vibraciones no muevan al personaje.
- **Velocidad:** proporcional a la inclinación (valores limitados a [-1, 1] y multiplicados por `speed`).

```csharp
float x = (a.x - baseline.x) * tiltSensitivity;
float z = -(a.z - baseline.z) * tiltSensitivity;   // z invertido
if (Mathf.Abs(x) < deadZone) x = 0f;
if (Mathf.Abs(z) < deadZone) z = 0f;
transform.Translate(new Vector3(x, 0, z) * speed * Time.deltaTime, Space.Self);
```

Los valores `x` y `z` se pasan además al Animator (con suavizado) para elegir la animación correspondiente de la tabla del Blend Tree.

#### c) Detención al salir del rango de latitud y longitud

En lugar de fijar los límites a mano, el rango se calcula **a partir de la posición GPS en la que se abre la app**: la primera lectura válida se guarda como origen y el rango válido es **origen ± 0,0002°** en latitud y longitud (unos 20 m).

```csharp
bool inside = Mathf.Abs((float)(d.latitude  - originLat)) <= range &&
              Mathf.Abs((float)(d.longitude - originLon)) <= range;
```

- **Dentro del rango:** funcionamiento normal.
- **Fuera del rango:** se ignora el acelerómetro, el personaje pasa a Idle y se activa un temporizador.
- **Fuera más de X segundos** (`secondsToDeath`): se activa `IsDead` y se reproduce Death.
- **Al volver al rango:** se desactiva `IsDead` y el personaje se reinicia en Idle.

#### d) Attack y Jump

- **Attack:** al tocar la pantalla (`Touchscreen.current.primaryTouch.press.wasPressedThisFrame`) se lanza el trigger `Attack`.
- **Jump:** se lee la aceleración lineal (`LinearAccelerationSensor`, que ya excluye la gravedad) y, si el valor en el eje vertical supera un umbral configurable (`jumpThreshold`), se lanza el trigger `Jump`. Se añade un tiempo de espera (`jumpCooldown`) para evitar disparos repetidos.

Ambas son acciones de un solo disparo (parámetros Trigger) y, al terminar, el Animator vuelve al estado de movimiento. Las dos se ignoran cuando el personaje está fuera del rango GPS.

### 4.5. Capturas

| Personaje en movimiento | Personaje en la APK |
|---|---|
| ![Ejercicio 2, captura 1](medi/3.jpg) | ![Ejercicio 2, captura 2](medi/4.jpg) |


### 4.6. Parámetros ajustables (Inspector)

| Parámetro | Valor por defecto | Descripción |
|---|---|---|
| `speed` | 4 | Velocidad máxima de desplazamiento |
| `deadZone` | 0,1 | Zona muerta del acelerómetro |
| `tiltSensitivity` | 2 | Amplificación de la inclinación |
| `rotationSpeed` | 4 | Velocidad del giro suave (Slerp) |
| `headingOffset` | 90 | Corrección de la brújula en LandscapeLeft |
| `jumpThreshold` | 1,5 | Umbral de aceleración vertical para saltar |
| `jumpCooldown` | 0,6 s | Tiempo mínimo entre saltos |
| `range` | 0,0002° | Semirrango GPS alrededor del origen |
| `secondsToDeath` | 5 s | Tiempo fuera de rango antes de Death |

### 4.7. Problemas encontrados y soluciones

- **Sensores en el editor:** no devuelven datos realistas, por lo que todas las pruebas se hicieron directamente en el móvil.
- **Gravedad en el acelerómetro:** el valor en reposo no es 0. Se resolvió con la calibración de la postura neutra.
- **Desfase de la brújula en horizontal:** se corrigió con `headingOffset`.
- **Precisión del GPS:** el error típico (3 a 10 m, mayor en interior) es comparable al rango de ±0,0002°, por lo que en interiores puede salir del rango sin moverse. Se puede ampliar `range` si ocurre.
- **Permisos:** sin el permiso de ubicación, ni el GPS ni `trueHeading` funcionan.

---

## 5. Cómo compilar y ejecutar

1. Abrir el proyecto en Unity con el módulo *Android Build Support* instalado.
2. *File > Build Settings*, seleccionar **Android** y *Switch Platform*.
3. Añadir la escena a la lista (*Add Open Scenes*).
4. En *Player Settings*: *Active Input Handling = Both*, *Default Orientation = Landscape Left*, Minimum API Level 24 o superior.
5. Activar la depuración USB en el móvil y pulsar **Build And Run**, o generar el `.apk` e instalarlo manualmente.
6. Al abrir la app, conceder el permiso de ubicación y tener el GPS activado. Sujetar el móvil en la postura de juego, que se guarda como postura neutra.

## 6. Conclusiones

Esta práctica ha permitido trabajar con los sensores del móvil a través del Input System y las APIs clásicas de Unity. Se ha comprobado que los sensores disponibles varían entre dispositivos, que sus valores dependen del entorno (interior frente a exterior) y que combinar varios de ellos (brújula, acelerómetro, GPS y pantalla táctil) permite crear interacciones multimodales con animaciones fluidas mediante un Blend Tree. 

## 7. Referencias

- Documentación del Input System: https://docs.unity3d.com/Packages/com.unity.inputsystem@0.9/api/UnityEngine.InputSystem.html
- Uso del GPS (`LocationService.Start`): https://docs.unity3d.com/ScriptReference/LocationService.Start.html
