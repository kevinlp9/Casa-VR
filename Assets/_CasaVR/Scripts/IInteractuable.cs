// Cualquier cosa de la casa con la que se pueda hacer algo al presionar E
// (puertas, lamparas, la tele, el coche...)
public interface IInteractuable
{
    string TextoAccion { get; }
    void Interactuar();
}
