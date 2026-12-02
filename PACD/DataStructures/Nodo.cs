using PACD.Domain;

namespace PACD.DataStructures;

// Nodo de la lista simplemente enlazada.
// Guarda un dato (el Contacto) y un enlace al siguiente nodo.
// Siguiente == null significa que este nodo es el ultimo de la lista.
public class Nodo
{
    public Contacto Dato { get; }

    // Enlace al siguiente nodo; es modificable porque la lista
    // "recablea" estos enlaces al insertar o eliminar.
    public Nodo? Siguiente { get; set; }

    public Nodo(Contacto dato)
    {
        Dato = dato ?? throw new ArgumentNullException(nameof(dato));
        // Un nodo recien creado no apunta a nada todavia.
        Siguiente = null;
    }
}
