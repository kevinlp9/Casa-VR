using UnityEngine;

// Tele de la sala. No pasa nada real, solo cambia de colores como si fueran canales jaja
public class Television : MonoBehaviour, IInteractuable
{
    public Renderer pantalla;
    public Light brillo;
    bool encendida;
    float t;

    public string TextoAccion => encendida ? "Apagar tele" : "Encender tele";

    public void Interactuar()
    {
        encendida = !encendida;
        if (!encendida)
        {
            pantalla.material.SetColor("_EmissionColor", Color.black);
            pantalla.material.color = new Color(0.05f, 0.05f, 0.05f);
            if (brillo) brillo.enabled = false;
        }
        else if (brillo) brillo.enabled = true;
    }

    void Start()
    {
        pantalla.material.EnableKeyword("_EMISSION");
        if (brillo) brillo.enabled = false;
    }

    void Update()
    {
        if (!encendida) return;
        t += Time.deltaTime;
        // cambio de "escena" cada ~2 segundos con algo de parpadeo
        float canal = Mathf.Floor(t / 2f);
        Color c = Color.HSVToRGB((canal * 0.137f) % 1f, 0.6f, 0.9f);
        c *= 0.85f + Mathf.PerlinNoise(t * 6f, 0f) * 0.3f;
        pantalla.material.SetColor("_EmissionColor", c);
        if (brillo) brillo.color = c;
    }
}
