using UnityEngine;

// Prender / apagar lamparas y focos
public class LamparaInteractiva : MonoBehaviour, IInteractuable
{
    public Light luz;
    public Renderer foco; // la parte que "brilla"
    public Color colorEncendido = new Color(1f, 0.92f, 0.7f);

    public string TextoAccion => luz != null && luz.enabled ? "Apagar luz" : "Encender luz";

    void Start()
    {
        if (luz == null) luz = GetComponentInChildren<Light>();
        Actualizar();
    }

    public void Interactuar()
    {
        if (luz == null) return;
        luz.enabled = !luz.enabled;
        Actualizar();
    }

    void Actualizar()
    {
        if (foco == null || luz == null) return;
        var mat = foco.material;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", luz.enabled ? colorEncendido * 1.5f : Color.black);
    }
}
