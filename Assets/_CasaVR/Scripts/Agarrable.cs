using UnityEngine;

// Objetos pequeños que se pueden levantar: vasos, platos, frutas, libros, etc.
[RequireComponent(typeof(Rigidbody))]
public class Agarrable : MonoBehaviour
{
    public string nombreVisible = "objeto";

    [HideInInspector] public Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void AlAgarrar()
    {
        rb.useGravity = false;
        rb.linearDamping = 10f;
        rb.angularDamping = 10f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void AlSoltar()
    {
        rb.useGravity = true;
        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
    }
}
