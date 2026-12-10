using UnityEngine;

// El porton del garaje sube y baja
public class PortonGaraje : MonoBehaviour, IInteractuable
{
    public float alturaSubida = 2.4f;
    public float rapidez = 1.2f;
    bool abierto;
    Vector3 posCerrado;

    public string TextoAccion => abierto ? "Bajar porton" : "Subir porton";

    void Start()
    {
        posCerrado = transform.localPosition;
    }

    public void Interactuar()
    {
        abierto = !abierto;
    }

    void Update()
    {
        Vector3 objetivo = posCerrado + (abierto ? Vector3.up * alturaSubida : Vector3.zero);
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, objetivo, rapidez * Time.deltaTime);
    }
}
