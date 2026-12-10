# Casa VR

Recorrido en primera persona por una casa amueblada (vista en PC). Unity 6 (6000.6.2f1), pipeline Built-in.

## Abrir
1. Unity Hub → **Add** → selecciona la carpeta `CasaVR`.
2. Abre la escena `Assets/_CasaVR/Escenas/Casa.unity` y dale **Play**.

## Controles
| Tecla | Acción |
|---|---|
| WASD | Caminar |
| Mouse | Mirar |
| Shift | Correr |
| Espacio | Saltar |
| E | Abrir puertas, prender luces/tele/faros, agarrar y soltar objetos |
| Click derecho | Lanzar el objeto que traes en la mano |
| Esc | Liberar el cursor |

## Qué tiene
- **Sala**: sillón, sillón individual, tele (se prende), mesa de centro, librero con libros, lámpara de pie, plantas, cuadros.
- **Cocina**: gabinetes, tarja, estufa, olla, refri con imanes, microondas, mesa con sillas, vasos, platos, tazas, frutero, botellas.
- **Comedor**: mesa para 5, platos, vasos, cubiertos, vino, vela, vitrina.
- **Recámara**: cama, burós, lámpara, ropero, escritorio con laptop, cuadernos.
- **Baño**: excusado, lavabo, espejo, regadera con cancel, toalla.
- **Garaje**: coche (faros se prenden), portón que sube, banco de trabajo, estante, botes de pintura.
- **Exterior**: pasto, árboles, arbustos, cerca, buzón, letrero de bienvenida, patio con asador.

Casi todos los objetos chicos se pueden agarrar con física.

## Cómo está hecho
Todo se construye por código con figuras básicas en `Assets/_CasaVR/Editor/GeneradorCasa.cs`.
Si cambias algo ahí, vuelve a generar la escena con el menú **Casa VR → Generar casa**.

Scripts en `Assets/_CasaVR/Scripts/`:
- `JugadorPrimeraPersona` – movimiento y cámara
- `InteraccionJugador` – raycast, mirilla, agarrar/soltar/lanzar
- `IInteractuable` – interfaz para todo lo que responde a la E
- `Puerta`, `PortonGaraje`, `LamparaInteractiva`, `Television`, `Coche`, `Agarrable`
# Casa-VR
