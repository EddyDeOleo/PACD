namespace PACD.Configuration;

// Parametros de validacion de la agenda.
// Se centralizan aqui (en lugar de "numeros magicos" dentro de las clases)
// y pueden cambiarse al crear la instancia sin tocar la logica.
public class OpcionesAgenda
{
    public int LongitudMinimaNombre { get; init; } = 2;
    public int LongitudMaximaNombre { get; init; } = 60;

    // Cantidad de digitos permitidos en el telefono (ignorando +, espacios, guiones y parentesis).
    public int DigitosMinimosTelefono { get; init; } = 7;
    public int DigitosMaximosTelefono { get; init; } = 15;

    // Patron basico de correo: algo@dominio.ext, sin espacios.
    public string PatronCorreo { get; init; } = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public int LongitudMaximaCorreo { get; init; } = 100;
}
