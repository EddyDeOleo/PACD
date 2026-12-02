using System.Text.RegularExpressions;
using PACD.Configuration;

namespace PACD.Application;

// Valida los datos de un contacto.
// Cada metodo devuelve null si el valor es valido, o el mensaje de error si no lo es.
// Asi la capa de presentacion puede volver a pedir solo el campo incorrecto.
public class ValidadorContacto
{
    private readonly OpcionesAgenda _opciones;
    private readonly Regex _regexCorreo;

    public ValidadorContacto(OpcionesAgenda opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
        _regexCorreo = new Regex(_opciones.PatronCorreo, RegexOptions.Compiled);
    }

    public string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return "El nombre no puede estar vacio.";
        }

        string limpio = nombre.Trim();

        if (limpio.Length < _opciones.LongitudMinimaNombre ||
            limpio.Length > _opciones.LongitudMaximaNombre)
        {
            return $"El nombre debe tener entre {_opciones.LongitudMinimaNombre} y {_opciones.LongitudMaximaNombre} caracteres.";
        }

        // Debe contener al menos una letra (evita nombres como "123" o "---").
        if (!limpio.Any(char.IsLetter))
        {
            return "El nombre debe contener al menos una letra.";
        }

        return null;
    }

    public string? ValidarTelefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono))
        {
            return "El telefono no puede estar vacio.";
        }

        string limpio = telefono.Trim();

        // Solo se aceptan digitos y los separadores habituales.
        foreach (char c in limpio)
        {
            bool permitido = char.IsDigit(c) || c == '+' || c == ' ' || c == '-' || c == '(' || c == ')';
            if (!permitido)
            {
                return "El telefono solo puede contener digitos, espacios, +, - y parentesis.";
            }
        }

        // El signo + solo es valido al inicio.
        if (limpio.LastIndexOf('+') > 0)
        {
            return "El signo + solo puede ir al inicio del telefono.";
        }

        int digitos = limpio.Count(char.IsDigit);
        if (digitos < _opciones.DigitosMinimosTelefono || digitos > _opciones.DigitosMaximosTelefono)
        {
            return $"El telefono debe tener entre {_opciones.DigitosMinimosTelefono} y {_opciones.DigitosMaximosTelefono} digitos.";
        }

        return null;
    }

    public string? ValidarCorreo(string? correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
        {
            return "El correo no puede estar vacio.";
        }

        string limpio = correo.Trim();

        if (limpio.Length > _opciones.LongitudMaximaCorreo)
        {
            return $"El correo no puede superar {_opciones.LongitudMaximaCorreo} caracteres.";
        }

        if (!_regexCorreo.IsMatch(limpio))
        {
            return "El correo no tiene un formato valido (ejemplo: usuario@dominio.com).";
        }

        return null;
    }
}
