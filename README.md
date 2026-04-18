# 🏀 Tiro Libre — Basketball Challenge

Juego 2D de simulación de tiro libre de baloncesto desarrollado en Unity. El jugador controla el ángulo y la potencia de lanzamiento para encestar en un aro con física realista.

## Descripción

**Tiro Libre — Basketball Challenge** es un juego donde el objetivo es encestar el balón en la canasta para sumar **+10 puntos** por cada canasta exitosa. El juego incluye previsualización de trayectoria, barra de potencia con gradiente de color y celebraciones con partículas al anotar.

## Capturas de Pantalla

| Gameplay | Celebración | Detalle |
|----------|-------------|---------|
| ![Gameplay](images/gameplay-1.png) | ![Celebración](images/gameplay-2.png) | ![Detalle canasta](images/gameplay-3.png) |

**Gameplay**: Vista general con el balón, línea de trayectoria, barra de potencia y panel de puntuación.

**Celebración**: Al encestar se muestra el panel "¡¡¡ CANASTA !!!" con partículas de confeti y +10 puntos.

## Controles

| Tecla | Acción |
|-------|--------|
| **W** | Aumentar ángulo de tiro |
| **S** | Disminuir ángulo de tiro |
| **ESPACIO** (mantener) | Cargar potencia de lanzamiento |
| **ESPACIO** (soltar) | Lanzar el balón |

## Mecánicas

- **Ángulo de tiro** ajustable entre 30° y 75°
- **Potencia de lanzamiento** de 2 a 14 unidades de fuerza
- **Previsualización de trayectoria** con línea punteada
- **Respawn automático** del balón a los 3 segundos
- **Celebración** con panel animado, fuegos artificiales y mensaje "¡CANASTA!"

## Tecnologías

| Tecnología | Versión |
|------------|---------|
| Unity | 6000.3.9f1 (Unity 6 LTS) |
| Lenguaje | C# |
| Render Pipeline | URP 17.3.0 (modo 2D) |
| Input System | 1.18.0 |
| TextMeshPro | 2.0.0 |

## Estructura del Proyecto

```
Assets/
├── Editor/          # Scripts de editor (generación de escena y sprites)
├── Materials/       # Materiales de física (BallBounce, RimBounce)
├── Prefabs/         # Prefab del balón (Ball.prefab)
├── Scripts/         # Lógica del juego
│   ├── GameManager.cs          # Gestor principal (Singleton), UI y celebraciones
│   ├── BallLauncher.cs         # Control de ángulo, potencia y lanzamiento
│   ├── ScoreZone.cs            # Detección de canastas (trigger)
│   └── CelebrationAnimator.cs  # Animación pop-in del panel de celebración
├── Sprites/         # Sprites generados proceduralmente
└── Scenes/          # Escena principal (SampleScene)
```

## Cómo Ejecutar

1. Abrir el proyecto en **Unity 6000.3.9f1** o superior
2. Abrir la escena `Assets/Scenes/SampleScene.unity`
3. Presionar **Play** en el editor de Unity

## Créditos

| Rol | Nombre |
|-----|--------|
| **Desarrollador** | Andrea Ramírez |
| **Motor** | Unity Technologies |
| **Asistente de desarrollo** | GitHub Copilot |
