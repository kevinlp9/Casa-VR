using UnityEngine;

// El coche del garaje: con E prendes/apagas los faros
public class Coche : MonoBehaviour, IInteractuable
{
    public Light[] faros;
    public Renderer[] calaveras; // luces traseras
    bool prendido;

    public string TextoAccion => prendido ? "Apagar faros" : "Prender faros";

    void Start()
    {
        Aplicar();
    }

    public void Interactuar()
    {
        prendido = !prendido;
        Aplicar();
    }

    void Aplicar()
    {
        foreach (var f in faros) if (f) f.enabled = prendido;
        foreach (var r in calaveras)
        {
            if (!r) continue;
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", prendido ? new Color(1.5f, 0.1f, 0.1f) : Color.black);
        }
    }
}
