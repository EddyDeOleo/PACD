using System.Text;
using PACD.Application;
using PACD.Domain;

namespace PACD.Presentation;

// Interfaz de consola: muestra el menu, pide datos y presenta resultados.
// No contiene logica de lista ni reglas de negocio; todo eso se delega al servicio.
public class MenuConsola
{
    private readonly ServicioAgenda _servicio;
    private readonly LectorConsola _lector;

    public MenuConsola(ServicioAgenda servicio, LectorConsola lector)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _lector = lector ?? throw new ArgumentNullException(nameof(lector));
    }

    public void Iniciar()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            bool salir = false;
            while (!salir)
            {
                MostrarMenu();
                string opcion = _lector.LeerLinea("Seleccione una opcion: ").Trim();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        AgregarContacto();
                        break;
                    case "2":
                        EliminarContacto();
                        break;
                    case "3":
                        MostrarContactos();
                        break;
                    case "4":
                        salir = true;
                        Console.WriteLine("Hasta luego.");
                        break;
                    default:
                        Console.WriteLine("  [!] Opcion no valida. Elija un numero del 1 al 4.");
                        break;
                }

                Console.WriteLine();
            }
        }
        catch (FinDeEntradaException)
        {
            Console.WriteLine();
            Console.WriteLine("Entrada finalizada. Cerrando la agenda.");
        }
    }

    private void MostrarMenu()
    {
        Console.WriteLine("=========== AGENDA DE CONTACTOS (PACD) ===========");
        Console.WriteLine("1. Agregar contacto al final");
        Console.WriteLine("2. Eliminar contacto por nombre");
        Console.WriteLine("3. Mostrar todos los contactos");
        Console.WriteLine("4. Salir");
        Console.WriteLine("==================================================");
    }

    private void AgregarContacto()
    {
        Console.WriteLine("--- Agregar contacto ---");

        string nombre = _lector.LeerValidado("Nombre: ", _servicio.Validador.ValidarNombre);
        string telefono = _lector.LeerValidado("Telefono: ", _servicio.Validador.ValidarTelefono);
        string correo = _lector.LeerValidado("Correo: ", _servicio.Validador.ValidarCorreo);

        ResultadoOperacion resultado = _servicio.AgregarContacto(nombre, telefono, correo);
        ImprimirResultado(resultado);
    }

    private void EliminarContacto()
    {
        Console.WriteLine("--- Eliminar contacto ---");

        // Se informa antes de pedir datos si no hay nada que eliminar.
        if (_servicio.EstaVacia)
        {
            Console.WriteLine("  [!] La agenda esta vacia; no hay contactos que eliminar.");
            return;
        }

        string nombre = _lector.LeerValidado("Nombre a eliminar: ", _servicio.Validador.ValidarNombre);
        ResultadoOperacion resultado = _servicio.EliminarContacto(nombre);
        ImprimirResultado(resultado);
    }

    private void MostrarContactos()
    {
        Console.WriteLine("--- Lista de contactos ---");

        if (_servicio.EstaVacia)
        {
            Console.WriteLine("La agenda esta vacia.");
            return;
        }

        // Se copian a una lista solo para calcular anchos de columna
        // y alinear la tabla; la lista enlazada original no se modifica.
        List<Contacto> contactos = _servicio.ObtenerContactos().ToList();

        int anchoNombre = Math.Max("Nombre".Length, contactos.Max(c => c.Nombre.Length));
        int anchoTelefono = Math.Max("Telefono".Length, contactos.Max(c => c.Telefono.Length));
        int anchoCorreo = Math.Max("Correo".Length, contactos.Max(c => c.Correo.Length));

        Console.WriteLine($"{"#",-3} {"Nombre".PadRight(anchoNombre)}  {"Telefono".PadRight(anchoTelefono)}  {"Correo".PadRight(anchoCorreo)}");
        Console.WriteLine(new string('-', 3 + 1 + anchoNombre + 2 + anchoTelefono + 2 + anchoCorreo));

        int posicion = 1;
        foreach (Contacto c in contactos)
        {
            Console.WriteLine($"{posicion,-3} {c.Nombre.PadRight(anchoNombre)}  {c.Telefono.PadRight(anchoTelefono)}  {c.Correo.PadRight(anchoCorreo)}");
            posicion++;
        }

        Console.WriteLine($"Total: {_servicio.Cantidad} contacto(s).");
    }

    private static void ImprimirResultado(ResultadoOperacion resultado)
    {
        string prefijo = resultado.Exito ? "[OK]" : "[!]";
        Console.WriteLine($"  {prefijo} {resultado.Mensaje}");
    }
}
