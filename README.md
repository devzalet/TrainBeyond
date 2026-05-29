# TrainBeyond Technical Test

Simulación de entrenamiento industrial desarrollada en Unity utilizando el Nuevo Input System.

---

## Descripción

Este proyecto consiste en un sistema de entrenamiento donde el usuario debe ajustar una secuencia específica de tuercas sobre pernos industriales siguiendo un orden correcto.

La simulación fue desarrollada con una arquitectura modular y desacoplada enfocada en escalabilidad, mantenibilidad y futuros sistemas de entrenamiento industrial o VR.

---

## Features

- Selección de pernos mediante Raycast
- Sistema de Hover y Selección
- Ajuste de tuercas mediante Scroll del Mouse
- Validación de secuencia correcta
- Feedback visual por estados
- Reinicio automático al cometer errores
- Sistema desacoplado basado en eventos
- Arquitectura modular y extensible
- UI básica de entrenamiento

---

## Arquitectura

El proyecto está dividido en responsabilidades independientes:

### InputReader
Encargado de capturar el input utilizando el Nuevo Input System.

### BoltSelector
Gestiona:
- Hover
- Raycast
- Selección de pernos

### BoltInteractionController
Coordina la interacción entre:
- Input
- Selección
- Mecánica de ajuste

### Bolt
Controla:
- Tightness
- Rotación
- Desplazamiento de la tuerca
- Estados visuales
- Eventos de completado

### BoltSequenceManager
Gestiona:
- Validación de secuencia
- Progreso del entrenamiento
- Reinicio de simulación
- Feedback de error/correcto

### UITrainingPanel
Muestra:
- Paso actual
- Estado del entrenamiento
- Instrucciones básicas

---

## Controles

| Acción | Control |
|---|---|
| Hover sobre perno | Mouse |
| Seleccionar perno | Click Izquierdo |
| Ajustar tuerca | Scroll Mouse |

---

## Tecnologías Utilizadas

- Unity
- C#
- New Input System
- Event-Driven Architecture
- TextMeshPro

---

## Objetivos de Diseño

- Arquitectura limpia y modular
- Sistemas desacoplados
- Fácil escalabilidad
- Preparado para futuras integraciones VR
- Simulación orientada a entrenamiento industrial

---

## Posibles Mejoras Futuras

- Sistema de torque realista
- Sonidos industriales
- Modo VR
- Métricas y analíticas
- Sistema de puntuación
- Temporizador
- Animaciones avanzadas
- Multiplayer training
- Evaluación de desempeño

---

## Preview

Agregar screenshots o GIFs del proyecto aquí.

```md
![Preview](Docs/screenshot.png)
