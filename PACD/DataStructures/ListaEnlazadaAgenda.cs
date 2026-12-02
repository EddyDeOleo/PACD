using PACD.Domain;

namespace PACD.DataStructures;

// Lista simplemente enlazada que almacena los contactos de la agenda.
// Solo se conserva una referencia a la cabeza (Primero); no se guarda
// un puntero a la cola, por lo que insertar al final exige recorrer la lista.
public class ListaEnlazadaAgenda
{
    // Cabeza de la lista. null => lista vacia.
    private Nodo? _primero;

    // Contador de nodos para no tener que recorrer la lista solo para contar.
    private int _cantidad;

    public int Cantidad => _cantidad;

    public bool EstaVacia => _primero == null;

    // Agrega un contacto al final de la lista.
    public void AgregarAlFinal(Contacto contacto)
    {
        if (contacto == null)
        {
            throw new ArgumentNullException(nameof(contacto));
        }

        Nodo nuevo = new Nodo(contacto);

        // Caso 1: lista vacia. El nuevo nodo pasa a ser la cabeza.
        if (_primero == null)
        {
            _primero = nuevo;
            _cantidad++;
            return;
        }

        // Caso 2: lista con elementos. Se recorre desde la cabeza hasta
        // el ultimo nodo, que es aquel cuyo Siguiente es null.
        Nodo actual = _primero;
        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        // Se enlaza el nuevo nodo detras del ultimo.
        // El nuevo nodo ya tiene Siguiente = null, asi que queda como final.
        actual.Siguiente = nuevo;
        _cantidad++;
    }

    // Elimina el primer contacto cuyo nombre coincida (sin distinguir mayusculas).
    // Devuelve true si se elimino algo y false si no se encontro (o la lista estaba vacia).
    public bool EliminarPorNombre(string nombre)
    {
        // Caso 1: lista vacia. No hay nada que buscar ni referencias que tocar.
        if (_primero == null)
        {
            return false;
        }

        // Caso 2: el nodo a eliminar es la cabeza.
        // Basta con mover la cabeza al segundo nodo (que puede ser null
        // si la lista tenia un solo elemento, dejandola vacia).
        if (Coincide(_primero.Dato, nombre))
        {
            _primero = _primero.Siguiente;
            _cantidad--;
            return true;
        }

        // Caso 3: nodo intermedio o final.
        // Se avanza con dos referencias: "anterior" y "actual", para poder
        // saltarse el nodo eliminado enlazando anterior -> actual.Siguiente.
        Nodo anterior = _primero;
        Nodo? actual = _primero.Siguiente;

        while (actual != null)
        {
            if (Coincide(actual.Dato, nombre))
            {
                // Si actual era el ultimo, actual.Siguiente es null y
                // anterior pasa a ser el nuevo ultimo. Si era intermedio,
                // anterior queda enlazado con el nodo que seguia.
                anterior.Siguiente = actual.Siguiente;
                _cantidad--;
                return true;
            }

            anterior = actual;
            actual = actual.Siguiente;
        }

        // Caso 4: se recorrio toda la lista sin encontrar el nombre.
        return false;
    }

    // Indica si ya existe un contacto con ese nombre (sin distinguir mayusculas).
    public bool ExisteNombre(string nombre)
    {
        Nodo? actual = _primero;
        while (actual != null)
        {
            if (Coincide(actual.Dato, nombre))
            {
                return true;
            }
            actual = actual.Siguiente;
        }
        return false;
    }

    // Recorre la lista secuencialmente desde la cabeza hasta el final
    // y entrega cada contacto. Si la lista esta vacia no entrega nada.
    public IEnumerable<Contacto> ObtenerTodos()
    {
        Nodo? actual = _primero;
        while (actual != null)
        {
            yield return actual.Dato;
            actual = actual.Siguiente;
        }
    }

    // Comparacion de nombres centralizada para que buscar, existir y
    // eliminar usen exactamente el mismo criterio.
    private static bool Coincide(Contacto contacto, string nombre)
    {
        return string.Equals(contacto.Nombre, nombre, StringComparison.OrdinalIgnoreCase);
    }
}
