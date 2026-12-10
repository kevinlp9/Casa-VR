using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento en primera persona para recorrer la casa desde la PC.
// WASD para caminar, mouse para mirar, Shift para correr, Espacio para saltar.
[RequireComponent(typeof(CharacterController))]
public class JugadorPrimeraPersona : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 2.5f;
    public float velocidadCorrer = 4.5f;
    public float fuerzaSalto = 1.1f;
    public float gravedad = -15f;

    [Header("Camara")]
    public Transform camara;
    public float sensibilidad = 2f;
    public float limiteVertical = 80f;

    [Header("Pasos (balanceo de la camara)")]
    public float alturaBalanceo = 0.04f;
    public float rapidezBalanceo = 9f;

    // acciones del Input System, armadas por codigo para no depender de un .inputactions
    InputAction accionMover, accionMirar, accionSaltar, accionCorrer;

    CharacterController controlador;
    float rotX;
    float velY;
    float contadorPasos;
    float alturaCamaraOriginal;

    void Awake()
    {
        accionMover = new InputAction("Mover", InputActionType.Value);
        accionMover.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        accionMover.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        accionMover.AddBinding("<Gamepad>/leftStick");

        accionMirar = new InputAction("Mirar", InputActionType.Value, "<Mouse>/delta");
        accionSaltar = new InputAction("Saltar", InputActionType.Button, "<Keyboard>/space");
        accionSaltar.AddBinding("<Gamepad>/buttonSouth");
        accionCorrer = new InputAction("Correr", InputActionType.Button, "<Keyboard>/leftShift");
        accionCorrer.AddBinding("<Gamepad>/leftStickPress");
    }

    void OnEnable()
    {
        accionMover.Enable(); accionMirar.Enable(); accionSaltar.Enable(); accionCorrer.Enable();
    }

    void OnDisable()
    {
        accionMover.Disable(); accionMirar.Disable(); accionSaltar.Disable(); accionCorrer.Disable();
    }

    void OnDestroy()
    {
        accionMover.Dispose(); accionMirar.Dispose(); accionSaltar.Dispose(); accionCorrer.Dispose();
    }

    void Start()
    {
        controlador = GetComponent<CharacterController>();
        if (camara == null) camara = GetComponentInChildren<Camera>().transform;
        alturaCamaraOriginal = camara.localPosition.y;
        BloquearCursor(true);
    }

    void Update()
    {
        Mirar();
        Mover();

        var teclado = Keyboard.current;
        var mouse = Mouse.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame) BloquearCursor(false);
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) BloquearCursor(true);
    }

    void Mirar()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // el delta viene en pixeles; el 0.1 lo deja parecido a como se sentia con el Input Manager viejo
        Vector2 delta = accionMirar.ReadValue<Vector2>() * 0.1f;
        float mx = delta.x * sensibilidad;
        float my = delta.y * sensibilidad;

        rotX -= my;
        rotX = Mathf.Clamp(rotX, -limiteVertical, limiteVertical);

        camara.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mx);
    }

    void Mover()
    {
        bool enSuelo = controlador.isGrounded;
        if (enSuelo && velY < 0) velY = -2f; // pegado al piso

        Vector2 entrada = accionMover.ReadValue<Vector2>();
        Vector3 dir = transform.right * entrada.x + transform.forward * entrada.y;
        if (dir.magnitude > 1f) dir.Normalize();

        bool corriendo = accionCorrer.IsPressed();
        float vel = corriendo ? velocidadCorrer : velocidadCaminar;
        controlador.Move(dir * vel * Time.deltaTime);

        if (enSuelo && accionSaltar.WasPressedThisFrame())
            velY = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);

        velY += gravedad * Time.deltaTime;
        controlador.Move(Vector3.up * velY * Time.deltaTime);

        // balanceo de la camara al caminar, para que no se sienta tan robotico
        Vector3 pos = camara.localPosition;
        if (enSuelo && dir.sqrMagnitude > 0.01f)
        {
            contadorPasos += Time.deltaTime * rapidezBalanceo * (corriendo ? 1.4f : 1f);
            pos.y = alturaCamaraOriginal + Mathf.Sin(contadorPasos) * alturaBalanceo;
        }
        else
        {
            pos.y = Mathf.Lerp(pos.y, alturaCamaraOriginal, Time.deltaTime * 6f);
        }
        camara.localPosition = pos;
    }

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}
