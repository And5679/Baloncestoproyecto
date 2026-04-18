# 🏀 Tiro Libre — Basketball Challenge

## Documentación del Proyecto

---

## 1. Información General

| Campo | Detalle |
|-------|---------|
| **Nombre del proyecto** | BaloncestoAndreaRamirez |
| **Tipo** | Juego 2D de tiro libre de baloncesto |
| **Motor** | Unity 6000.3.9f1 (Unity 6 LTS) |
| **Plataforma** | PC / macOS |
| **Lenguaje** | C# |
| **Render Pipeline** | Universal Render Pipeline (URP) 17.3.0 — modo 2D |

---

## 2. Descripción del Juego

**Tiro Libre — Basketball Challenge** es un juego 2D de simulación de tiro libre de baloncesto. El jugador controla el ángulo y la potencia de lanzamiento de un balón para intentar encestar en un aro con física realista.

### Objetivo
Encestar el balón en la canasta para sumar **+10 puntos** por cada canasta exitosa.

### Mecánicas principales
- **Control de ángulo**: El jugador ajusta el ángulo de tiro (30°–75°) usando las teclas W/S
- **Carga de potencia**: Manteniendo la barra espaciadora se carga la potencia (2–14 unidades de fuerza)
- **Lanzamiento**: Al soltar la barra espaciadora se lanza el balón con la fuerza y ángulo seleccionados
- **Respawn automático**: El balón reaparece 3 segundos después de cada lanzamiento
- **Previsualización de trayectoria**: Una línea punteada muestra la trayectoria estimada del balón
- **Celebración**: Al anotar se muestra un panel de celebración con fuegos artificiales y mensaje "¡CANASTA!"

---

## 3. Controles

| Tecla | Acción |
|-------|--------|
| **W** | Aumentar ángulo de tiro |
| **S** | Disminuir ángulo de tiro |
| **ESPACIO** (mantener) | Cargar potencia de lanzamiento |
| **ESPACIO** (soltar) | Lanzar el balón |

---

## 4. Tecnologías y Paquetes Utilizados

### Motor y Framework
- **Unity 6000.3.9f1** (Unity 6 LTS) — Motor de videojuegos multiplataforma
- **C#** — Lenguaje de programación para toda la lógica del juego

### Paquetes de Unity
| Paquete | Versión | Uso |
|---------|---------|-----|
| Universal Render Pipeline (URP) | 17.3.0 | Pipeline de renderizado 2D |
| Input System | 1.18.0 | Sistema de entrada (modo "Both": legacy + new) |
| TextMeshPro (uGUI) | 2.0.0 | Textos de interfaz de usuario de alta calidad |
| 2D Animation | 13.0.4 | Soporte de sprites y animaciones 2D |
| 2D Sprite | 1.0.0 | Manejo de sprites |
| 2D SpriteShape | 13.0.0 | Formas de sprite |
| Particle System | 1.0.0 | Sistema de partículas para efectos de celebración |
| Physics 2D | 1.0.0 | Motor de física 2D (gravedad, colisiones, rebotes) |

### Herramientas de desarrollo
- **Visual Studio / VS Code** — Editor de código
- **Coplay MCP Plugin** (beta) — Automatización del editor Unity via MCP

---

## 5. Arquitectura del Proyecto

### 5.1 Estructura de Carpetas

```
Assets/
├── Editor/                    # Scripts de editor (no se incluyen en build)
│   ├── RebuildSceneV3.cs      # Constructor de escena principal
│   ├── AddBasketballLogo.cs   # Generador del logo/banner
│   ├── FixNetVisual.cs        # Corrector visual de la red
│   └── ...                    # Scripts de editor auxiliares
├── Materials/
│   ├── BallBounce.asset       # Material de física del balón (bounce: 0.55)
│   └── RimBounce.asset        # Material de física del aro (bounce: 0.45)
├── Prefabs/
│   └── Ball.prefab            # Prefab del balón de basketball
├── Scripts/                   # Lógica del juego (incluidos en build)
│   ├── GameManager.cs         # Gestor principal del juego
│   ├── BallLauncher.cs        # Control de lanzamiento del balón
│   ├── ScoreZone.cs           # Detección de canastas
│   └── CelebrationAnimator.cs # Animación de celebración
├── Sprites/                   # Texturas generadas proceduralmente
│   ├── Basketball.png         # Sprite del balón
│   ├── BasketballLogo.png     # Logo para el banner
│   ├── Net.png                # Sprite de la red/malla
│   ├── Backboard.png          # Sprite del tablero
│   ├── Circle.png             # Sprite circular (tips del aro)
│   └── Square.png             # Sprite cuadrado (base)
└── Scenes/
    └── SampleScene.unity      # Escena principal del juego
```

### 5.2 Escena del Juego (Jerarquía)

```
SampleScene
├── Main Camera              # Cámara ortográfica (size: 4.5)
├── Global Light 2D          # Iluminación global 2D
├── Background               # Cielo azul
├── CourtFloor               # Piso de cancha de madera
├── CourtLine / ThreePointLine / FloorShine  # Detalles de la cancha
├── Ground                   # Collider del suelo (invisible)
├── WallLeft / WallRight     # Paredes laterales (colliders)
├── Ceiling                  # Techo (collider)
├── HoopPole                 # Poste del aro
├── HoopArm                  # Brazo/soporte horizontal
├── Hoop                     # Estructura del aro (parent, escala 1.5x)
│   ├── Backboard            # Tablero blanco con borde
│   ├── BackboardTarget      # Cuadro rojo del tablero
│   ├── RimBracket           # Soporte del aro
│   ├── RimVisual            # Barra naranja del aro
│   ├── RimLeft / RimRight   # Extremos del aro (con CircleCollider2D)
│   ├── ScoreZone            # Zona trigger de puntuación
│   └── Net                  # Red/malla colgante
├── BallSpawnPoint           # Punto de aparición del balón
│   ├── AimLine              # Línea de apuntado (LineRenderer)
│   └── TrajectoryLine       # Previsualización de trayectoria
├── CelebrationParticles     # Sistema de partículas (fuegos artificiales)
├── GameManager              # Gestor del juego (Singleton)
├── Canvas                   # UI Canvas (ScreenSpace Overlay)
│   ├── ScorePanel           # Panel de puntuación y ángulo
│   ├── PowerPanel           # Barra de potencia con valor numérico
│   ├── InstructionsPanel    # Panel de instrucciones
│   ├── LogoPanel            # Banner "TIRO LIBRE" con logos de basketball
│   └── CelebrationPanel     # Panel de celebración (oculto por defecto)
└── EventSystem              # Sistema de eventos de UI
```

---

## 6. Scripts — Descripción Detallada

### 6.1 GameManager.cs
**Patrón**: Singleton  
**Responsabilidad**: Gestionar el estado global del juego, UI y celebraciones.

| Método | Descripción |
|--------|-------------|
| `AddScore(int points)` | Suma puntos y activa celebración |
| `UpdatePowerBar(float normalized, float forceValue)` | Actualiza la barra de potencia (color gradiente verde→rojo) y texto de fuerza |
| `UpdateAngleDisplay(float angle)` | Actualiza el texto del ángulo en pantalla |
| `ShowCelebration()` | Muestra panel "¡CANASTA!" + dispara partículas |
| `HideCelebration()` | Oculta el panel de celebración tras 2.5 segundos |

### 6.2 BallLauncher.cs
**Responsabilidad**: Control completo del lanzamiento del balón.

| Método | Descripción |
|--------|-------------|
| `HandleAngleInput()` | Lee teclas W/S para ajustar ángulo (30°–75°) |
| `HandlePowerInput()` | Lee ESPACIO para carga de potencia (2–14) |
| `Launch()` | Aplica fuerza de impulso + torque al Rigidbody2D |
| `SpawnBall()` | Instancia un nuevo balón desde el prefab |
| `ResetShot()` | Destruye balón actual y genera uno nuevo (tras 3s) |
| `UpdateAimVisual()` | Actualiza la línea de apuntado amarilla |
| `UpdateTrajectoryPreview()` | Simula y dibuja la trayectoria del balón |

**Parámetros de física del balón**:
- Gravedad: 1.8
- Masa: 0.5 kg
- Drag lineal: 0.1
- Drag angular: 0.3
- Torque al lanzar: -2 (efecto de spin)

### 6.3 ScoreZone.cs
**Responsabilidad**: Detectar cuando el balón pasa por el aro.

- Usa `OnTriggerEnter2D` con un `BoxCollider2D` configurado como trigger
- Verifica que el objeto tenga el tag `"Ball"`
- Suma 10 puntos via `GameManager.Instance.AddScore(10)`

### 6.4 CelebrationAnimator.cs
**Responsabilidad**: Animación pop-in del panel de celebración.

- Se activa cuando el `GameObject` se habilita (`OnEnable`)
- Escala de 0 → 1.15 → 1.0 en 0.35 segundos (efecto elástico)

---

## 7. Sistema de Física

### Materiales de Física 2D

| Material | Rebote | Fricción | Uso |
|----------|--------|----------|-----|
| **BallBounce** | 0.55 | 0.5 | Aplicado al CircleCollider2D del balón |
| **RimBounce** | 0.45 | 0.35 | Aplicado a los colliders del aro |

### Colliders del escenario
- **Ground**: BoxCollider2D (suelo, debajo de la pantalla)
- **WallLeft / WallRight**: BoxCollider2D (paredes laterales)
- **Ceiling**: BoxCollider2D (techo)
- **Backboard**: BoxCollider2D (tablero — rebota el balón)
- **RimLeft / RimRight**: CircleCollider2D con RimBounce
- **ScoreZone**: BoxCollider2D (trigger — no bloquea, solo detecta)

### Fórmula de lanzamiento
```
dirección = (cos(ángulo), sin(ángulo))
fuerza = dirección × potencia
rb.AddForce(fuerza, ForceMode2D.Impulse)
rb.AddTorque(-2f, ForceMode2D.Impulse)
```

---

## 8. Interfaz de Usuario (UI)

La UI usa **Canvas en ScreenSpace Overlay** con **CanvasScaler** a referencia 1920×1080.

| Panel | Ubicación | Contenido |
|-------|-----------|-----------|
| **LogoPanel** | Centro arriba | Banner "TIRO LIBRE — BASKETBALL CHALLENGE" con iconos de balón |
| **ScorePanel** | Esquina superior izquierda | "Puntos: X" y "Ángulo: X°" |
| **PowerPanel** | Esquina inferior izquierda | Barra de potencia con gradiente de color + "Fuerza: X.X" |
| **InstructionsPanel** | Esquina inferior derecha | Controles del juego |
| **CelebrationPanel** | Pantalla completa (oculto) | "¡¡¡ CANASTA !!!" + "+10 PUNTOS" + estrellas |

---

## 9. Efectos Visuales

### Sprites Procedurales
Todos los sprites del juego se generan proceduralmente mediante código C# en los scripts de Editor:
- **Basketball**: Esfera naranja con líneas de costura, sombreado y highlight
- **Net**: Malla en forma de trapecio invertido con cuerdas verticales y horizontales
- **Backboard**: Rectángulo blanco con borde gris
- **BasketballLogo**: Versión de alta resolución del balón para el banner UI

### Sistema de Partículas (Celebración)
- **120 partículas** en burst al anotar
- Color gradiente: rojo → dorado
- Gravedad: 0.5 (caen como confeti)
- Fade out por opacidad y reducción de tamaño
- Duración: ~3 segundos
- Rotación aleatoria

---

## 10. Configuración del Input

El proyecto usa **modo "Both"** (`activeInputHandler: 2` en ProjectSettings):
- Los scripts usan la **API Legacy de Input** (`Input.GetKey`, `Input.GetKeyDown`, `Input.GetKeyUp`)
- El **New Input System** está instalado pero se mantiene en modo compatible

---

## 11. Cómo Ejecutar el Proyecto

1. Abrir el proyecto en **Unity 6000.3.9f1** o superior
2. Abrir la escena `Assets/Scenes/SampleScene.unity`
3. Presionar **Play** en el editor de Unity
4. Usar los controles:
   - **W/S** para ajustar ángulo
   - **ESPACIO** (mantener y soltar) para lanzar

---

## 12. Créditos

| Rol | Nombre |
|-----|--------|
| **Desarrollador** | Andrea Ramírez |
| **Motor** | Unity Technologies |
| **Asistente de desarrollo** | GitHub Copilot (Claude) |

---

*Documento generado el 17 de abril de 2026*
