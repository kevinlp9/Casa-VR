using UnityEngine;

// Se pone en el objeto "bisagra" de la puerta (el pivote), no en la hoja.
public class Puerta : MonoBehaviour, IInteractuable
{
    public float anguloAbierta = 95f;
    public float rapidez = 4f;
    public bool abierta;

    Quaternion rotCerrada;
    Quaternion rotAbierta;

    public string TextoAccion => abierta ? "Cerrar puerta" : "Abrir puerta";

    void Start()
    {
        rotCerrada = transform.localRotation;
        rotAbierta = rotCerrada * Quaternion.Euler(0, anguloAbierta, 0);
    }

    public void Interactuar()
    {
        abierta = !abierta;
    }

    void Update()
    {
        var objetivo = abierta ? rotAbierta : rotCerrada;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, objetivo, Time.deltaTime * rapidez);
    }
}
