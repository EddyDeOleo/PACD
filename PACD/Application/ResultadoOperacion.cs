namespace PACD.Application;

// Resultado simple de una operacion: evita lanzar excepciones para
// situaciones normales (por ejemplo, "contacto no encontrado").
public class ResultadoOperacion
{
    public bool Exito { get; }
    public string Mensaje { get; }

    private ResultadoOperacion(bool exito, string mensaje)
    {
        Exito = exito;
        Mensaje = mensaje;
    }

    public static ResultadoOperacion Correcto(string mensaje) => new ResultadoOperacion(true, mensaje);

    public static ResultadoOperacion Fallido(string mensaje) => new ResultadoOperacion(false, mensaje);
}
