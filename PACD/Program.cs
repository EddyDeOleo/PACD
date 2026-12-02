using PACD.Application;
using PACD.Configuration;
using PACD.DataStructures;
using PACD.Presentation;

namespace PACD
{
    // Program.cs solo arma las dependencias e inicia el menu.
    // No contiene logica de negocio ni de la lista enlazada.
    public class Program
    {
        public static void Main(string[] args)
        {
            OpcionesAgenda opciones = new OpcionesAgenda();
            ListaEnlazadaAgenda lista = new ListaEnlazadaAgenda();
            ValidadorContacto validador = new ValidadorContacto(opciones);
            ServicioAgenda servicio = new ServicioAgenda(lista, validador);
            LectorConsola lector = new LectorConsola();

            MenuConsola menu = new MenuConsola(servicio, lector);
            menu.Iniciar();
        }
    }
}