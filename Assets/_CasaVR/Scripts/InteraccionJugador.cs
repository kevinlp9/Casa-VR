using UnityEngine;
using UnityEngine.InputSystem;

// Va en la camara del jugador.
// E = interactuar / agarrar / soltar,  click derecho = aventar lo que tengas en la mano
public class InteraccionJugador : MonoBehaviour
{
    public float alcance = 2.8f;
    public float distanciaSostener = 1.2f;
    public float fuerzaLanzar = 7f;

    InputAction accionUsar, accionLanzar;

    Agarrable enMano;
    string mensaje = "";
    GUIStyle estiloTexto;

    void Awake()
    {
        accionUsar = new InputAction("Usar", InputActionType.Button, "<Keyboard>/e");
        accionUsar.AddBinding("<Gamepad>/buttonWest");
        accionLanzar = new InputAction("Lanzar", InputActionType.Button, "<Mouse>/rightButton");
        accionLanzar.AddBinding("<Gamepad>/rightTrigger");
    }

    void OnEnable() { accionUsar.Enable(); accionLanzar.Enable(); }
    void OnDisable() { accionUsar.Disable(); accionLanzar.Disable(); }
    void OnDestroy() { accionUsar.Dispose(); accionLanzar.Dispose(); }

    void Update()
    {
        mensaje = "";
        bool usar = accionUsar.WasPressedThisFrame();

        if (enMano != null)
        {
            Sostener();
            mensaje = "[E] Soltar " + enMano.nombreVisible + "    [Click der.] Lanzar";

            if (usar) Soltar(false);
            else if (accionLanzar.WasPressedThisFrame()) Soltar(true);
            return;
        }

        Ray rayo = new Ray(transform.position, transform.forward);
        if (!Physics.Raycast(rayo, out RaycastHit hit, alcance, ~0, QueryTriggerInteraction.Ignore))
            return;

        var agarrable = hit.collider.GetComponentInParent<Agarrable>();
        if (agarrable != null)
        {
            mensaje = "[E] Agarrar " + agarrable.nombreVisible;
            if (usar) Agarrar(agarrable);
            return;
        }

        var interactuable = hit.collider.GetComponentInParent<IInteractuable>();
        if (interactuable != null)
        {
            mensaje = "[E] " + interactuable.TextoAccion;
            if (usar) interactuable.Interactuar();
        }
    }

    void Agarrar(Agarrable a)
    {
        enMano = a;
        enMano.AlAgarrar();
    }

    void Sostener()
    {
        Vector3 destino = transform.position + transform.forward * distanciaSostener;
        Vector3 diferencia = destino - enMano.rb.position;

        // si se atora detras de una pared lo soltamos para que no salga volando
        if (diferencia.magnitude > 2.5f)
        {
            Soltar(false);
            return;
        }
        enMano.rb.linearVelocity = diferencia * 12f;
    }

    void Soltar(bool lanzar)
    {
        enMano.AlSoltar();
        if (lanzar) enMano.rb.AddForce(transform.forward * fuerzaLanzar, ForceMode.VelocityChange);
        enMano = null;
    }

    void OnGUI()
    {
        if (estiloTexto == null)
        {
            estiloTexto = new GUIStyle(GUI.skin.label);
            estiloTexto.fontSize = 20;
            estiloTexto.alignment = TextAnchor.MiddleCenter;
            estiloTexto.normal.textColor = Color.white;
        }

        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        // mirilla
        GUI.Label(new Rect(cx - 10, cy - 12, 20, 24), "+", estiloTexto);

        if (mensaje != "")
        {
            var r = new Rect(cx - 300, cy + 40, 600, 30);
            // sombrita para que se lea sobre paredes claras
            var colorAntes = estiloTexto.normal.textColor;
            estiloTexto.normal.textColor = Color.black;
            GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), mensaje, estiloTexto);
            estiloTexto.normal.textColor = colorAntes;
            GUI.Label(r, mensaje, estiloTexto);
        }

        GUI.Label(new Rect(10, 10, 400, 25), "WASD mover | Shift correr | E usar | Esc cursor");
    }
}
