# Jumper-Box 3D

**Jumper-Box 3D** es un videojuego de plataformas 2.5D/3D desarrollado en **Unity 6 (URP)** para la asignatura **Desarrollo de VideoJuegos (Primavera 2026)** del área de Informática y Telecomunicaciones. El jugador controla a un personaje cúbico personalizado que debe superar obstáculos, barreras, plataformas móviles horizontales y verticales, y trampas giratorias a lo largo de **dos escenarios conectados**, recolectando todas las monedas 3D rotatorias en el menor tiempo posible. Para avanzar al segundo escenario es obligatorio reunir las 5 monedas iniciales y desbloquear la puerta física que cambia de color y transfiere al jugador conservando la cámara, el control y el estado de la partida, mientras cambia el entorno visual y guarda un checkpoint automático. El juego incluye doble salto, sombra guía de aterrizaje, sistema de 3 vidas, partículas 3D, temporizador visible en pantalla que se detiene al completar las 10 monedas, panel de victoria con conteo final, pantalla de derrota y menú de pausa con control de volumen mediante AudioMixer.

## Aportes del Equipo

* **Samuel Riquelme:** Desarrollo del controlador del jugador (`PlayerController3D.cs`) con movimiento 2.5D, doble salto y detección de suelo; modelado 3D del personaje; diseño e implementación de los dos escenarios, barreras, plataformas móviles (`PlataformaMovil.cs`) y obstáculos giratorios (`ObstaculoGiratorio.cs`); lógica de conexión y puerta bloqueada entre escenarios (`PuertaEscenario.cs`) con cambio dinámico de fondo; efectos de partículas 3D; compilación del ejecutable para Windows (`.exe`) y publicación en GitHub y Releases.
* **Camilo Caripán:** Desarrollo de la lógica del *Game Loop* y condición de victoria (`GameManager.cs`); implementación del sistema de vidas y *checkpoints* (`PlayerRespawn.cs`) y del temporizador en tiempo real (`Temporizador.cs`); diseño e integración de toda la interfaz de usuario (`Canvas`, `TextMeshPro` y fondos en `MainMenu`, `PanelPausa`, `PanelVictoria`, `GameOver` y `Victory`) junto a la navegación de escenas (`SceneLoader.cs`, `MenuPausa.cs`); configuración del sistema de audio (`AudioManager.cs` y `MainMixer` con canales `Master`, `BGM` y `SFX`); pruebas funcionales y documentación técnica.

## Controles

* **Moverse:** `A` / `D` o Flechas `←` / `→`
* **Saltar / Doble Salto:** `Espacio`
* **Pausa y Volumen:** `Esc`
* **Menús:** Mouse

## Cómo jugar

1. Ve a la sección **Releases** de este repositorio y descarga el archivo `.zip` de la versión **`v1.0`**.
2. Descomprime la carpeta completa (sin separar el `.exe` de los archivos `UnityPlayer.dll` y la carpeta `*_Data`).
3. Ejecuta **`Jumper-Box 3D.exe`** para iniciar desde el menú principal.

##Tecnologías y Dependencias

* **Motor:** Unity `6000.2.3f1` (Unity 6)
* **Render Pipeline:** Universal Render Pipeline (URP 3D)
* **Lenguaje:** C#
* **Física:** Unity 3D Physics (`Rigidbody`, `BoxCollider`, `Physics.CheckBox`, triggers kinemáticos)
* **UI:** Unity UI (`Canvas`, `CanvasScaler`, `Raw Image`) + **TextMeshPro**
* **Audio:** `AudioSource` + `AudioMixer` (`MainMixer` con canales `Master`, `BGM` y `SFX`)
* **Efectos:** Unity Particle System (renderizado por `Mesh: Cube`)
* **Plataforma objetivo:** PC Windows (64-bit)
