using PACD.DataStructures;
using PACD.Domain;

namespace PACD.Application;

// Casos de uso de la agenda. Une la validacion con la lista enlazada
// y deja a la consola solo la tarea de pedir datos y mostrar resultados.
public class ServicioAgenda
{
    private readonly ListaEnlazadaAgenda _lista;
    private readonly ValidadorContacto _validador;

    public ServicioAgenda(ListaEnlazadaAgenda lista, ValidadorContacto validador)
    {
        _lista = lista ?? throw new ArgumentNullException(nameof(lista));
        _validador = validador ?? throw new ArgumentNullException(nameof(validador));
    }

    public ValidadorContacto Validador => _validador;

    public int Cantidad => _lista.Cantidad;

    public bool EstaVacia => _lista.EstaVacia;

    public ResultadoOperacion AgregarContacto(string nombre, string telefono, string correo)
    {
        // Se vuelve a validar aqui para que el servicio sea seguro
        // aunque se use desde otra interfaz distinta de la consola.
        string? error = _validador.ValidarNombre(nombre)
                        ?? _validador.ValidarTelefono(telefono)
                        ?? _validador.ValidarCorreo(correo);
        if (error != null)
        {
            return ResultadoOperacion.Fallido(error);
        }

        string nombreLimpio = NormalizarNombre(nombre);

        // El nombre es la clave para eliminar, asi que no se permiten repetidos.
        if (_lista.ExisteNombre(nombreLimpio))
        {
            return ResultadoOperacion.Fallido($"Ya existe un contacto llamado \"{nombreLimpio}\".");
        }

        _lista.AgregarAlFinal(new Contacto(nombreLimpio, telefono.Trim(), correo.Trim()));
        return ResultadoOperacion.Correcto($"Contacto \"{nombreLimpio}\" agregado al final de la agenda.");
    }

    public ResultadoOperacion EliminarContacto(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return ResultadoOperacion.Fallido("El nombre a eliminar no puede estar vacio.");
        }

        if (_lista.EstaVacia)
        {
            return ResultadoOperacion.Fallido("La agenda esta vacia; no hay contactos que eliminar.");
        }

        string nombreLimpio = NormalizarNombre(nombre);

        if (_lista.EliminarPorNombre(nombreLimpio))
        {
            return ResultadoOperacion.Correcto($"Contacto \"{nombreLimpio}\" eliminado correctamente.");
        }

        return ResultadoOperacion.Fallido($"No se encontro ningun contacto llamado \"{nombreLimpio}\".");
    }

    public IEnumerable<Contacto> ObtenerContactos()
    {
        return _lista.ObtenerTodos();
    }

    // Recorta los extremos y colapsa espacios repetidos: "  Ana   Perez " -> "Ana Perez".
    private static string NormalizarNombre(string nombre)
    {
        return string.Join(' ', nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
