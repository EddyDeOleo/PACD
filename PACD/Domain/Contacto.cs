namespace PACD.Domain;

// Entidad de dominio: representa un contacto de la agenda.
// Es inmutable (solo get) para que, una vez creado y validado,
// sus datos no cambien por accidente mientras vive dentro de un nodo.
public class Contacto
{
    public string Nombre { get; }
    public string Telefono { get; }
    public string Correo { get; }

    public Contacto(string nombre, string telefono, string correo)
    {
        // Defensa final: la validacion de formato ocurre en la capa Application,
        // pero la entidad nunca debe quedar con valores nulos.
        Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
        Telefono = telefono ?? throw new ArgumentNullException(nameof(telefono));
        Correo = correo ?? throw new ArgumentNullException(nameof(correo));
    }

    public override string ToString()
    {
        return $"{Nombre} | {Telefono} | {Correo}";
    }
}
