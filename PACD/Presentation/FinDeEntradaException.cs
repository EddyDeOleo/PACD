namespace PACD.Presentation;

// Se lanza cuando la consola ya no puede leer mas datos (por ejemplo, Ctrl+D / Ctrl+Z).
// Permite cerrar el programa de forma limpia en vez de quedar en un ciclo infinito.
public class FinDeEntradaException : Exception
{
    public FinDeEntradaException() : base("Se cerro la entrada de la consola.")
    {
    }
}
