using System;

// Clase que representa un libro
public class Libro
{
    // Atributos de la clase Libro
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int AnioEdicion { get; set; }

    // Constructor de la clase Libro
    public Libro(string nombre, string autor, int anioEdicion)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.AnioEdicion = anioEdicion;
    }

    // Propiedades para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }
    
   public string autor
    {
        get => Autor;
        set => Autor = value;
    }

    public int anioEdicion
    {
        get => AnioEdicion;
        set
        {
            if (value > 0)
            {
                AnioEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año de edición debe ser válido.");
            }
        }
    }



 // Método para mostrar la información del libro
    public void MostrarInformacion()
    {
        Console.WriteLine($"Título: {Nombre}, Autor: {Autor}, Año de Edición: {AnioEdicion}");
    }

    // Método para evaluar si el libro tiene menos de un año de antigüedad
    public bool EsReciente()
    {
        int anioActual = DateTime.Now.Year;
        return (anioActual - AnioEdicion) < 1;
    }
}
// Código para evaluar un libro según su año de edición
public class Program
{
    public static void Main(string[] args)
    {
        var miLibro = new Libro("Broma Infinita", "David Foster Wallace", 1996);
        miLibro.MostrarInformacion();

        if (miLibro.EsReciente())
        {
            Console.WriteLine("El libro es reciente (menos de un año de antigüedad).");
        }
        else
        {
            Console.WriteLine("El libro no es reciente.");
        }

        // Cambiamos el año de edición para probar
        //miLibro.anioEdicion = DateTime.Now.Year - 2;
        //miLibro.MostrarInformacion();

        if (miLibro.EsReciente())
        {
            Console.WriteLine("El libro es reciente.");
        }
        else
        {
            Console.WriteLine("El libro no es reciente.");
        }
    }
}
