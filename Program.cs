using System;

public interface Inotificacion
{ 
void Enviar(string mensaje);
}

public class EmailNotificacion : Inotificacion
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando notificación por correo electrónico: {mensaje}");
    }
}

public class NotificacionSMS : Inotificacion
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando notificación por SMS: {mensaje}");
    }
}

//Fabrica
//permite evitar la redundancia de codigo
public static class NotificacionFactory
{
    public static Inotificacion Crear(string tipo)
    {
        switch (tipo.ToLower())
        { 
        case "email":return new EmailNotificacion();
        case "sms":  return new NotificacionSMS();
        default: throw new ArgumentException("Tipo no soportado");
        }
    }

}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese tipo de notificacion (mail/sms): ");
        string tipo = Console.ReadLine();

        Inotificacion notificacion = NotificacionFactory.Crear(tipo);
        notificacion.Enviar("Este es un mensaje de prueba.");

        Console.ReadLine();
    }
}


