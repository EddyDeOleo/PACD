namespace PACD.Presentation;

// Encapsula la lectura por consola para no repetir ciclos de "pedir hasta que sea valido".
public class LectorConsola
{
    public string LeerLinea(string etiqueta)
    {
        Console.Write(etiqueta);
        string? linea = Console.ReadLine();

        // ReadLine devuelve null cuando no hay mas entrada.
        if (linea == null)
        {
            throw new FinDeEntradaException();
        }

        return linea;
    }

    // Pide un dato y repite la pregunta hasta que el validador no devuelva error.
    public string LeerValidado(string etiqueta, Func<string?, string?> validador)
    {
        while (true)
        {
            string valor = LeerLinea(etiqueta);
            string? error = validador(valor);

            if (error == null)
            {
                return valor;
            }

            Console.WriteLine($"  [!] {error}");
        }
    }
}
