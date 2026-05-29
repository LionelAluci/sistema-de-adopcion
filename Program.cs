using System;
using System.Collections.Generic;

namespace CentroAdopcion
{
    public abstract class Animal
    {
        public string Nombre { get; }
        public string Raza { get; }

        protected Animal(string nombre, string raza)
        {
            Nombre = nombre;
            Raza = raza;
        }

        public abstract void HacerSonido();
    }

    public class Perro : Animal
    {
        public Perro(string nombre, string raza) : base(nombre, raza) { }

        public override void HacerSonido()
        {
            Console.Write("guau, guau");
        }
    }

    public class Gato : Animal
    {
        public Gato(string nombre, string raza) : base(nombre, raza) { }

        public override void HacerSonido()
        {
            Console.Write("miau, miau");
        }
    }

    public class Persona
    {
        public string Nombre { get; }
        public string Dni { get; }

        private List<Animal> _mascotasAdoptadas;

        public IReadOnlyList<Animal> MascotasAdoptadas => _mascotasAdoptadas;

        public Persona(string nombre, string dni)
        {
            Nombre = nombre;
            Dni = dni;
            _mascotasAdoptadas = new List<Animal>();
        }

        public void AdoptarAnimal(Animal animal)
        {
            _mascotasAdoptadas.Add(animal);
        }
    }

    public class Refugio
    {
        private List<Animal> _animalesDisponibles = new List<Animal>();
        private List<Persona> _personasRegistradas = new List<Persona>();

        public Refugio()
        {
            PrecargarDatos();
        }

        private void PrecargarDatos()
        {
            _animalesDisponibles.Add(new Perro("Rocco", "Labrador"));
            _animalesDisponibles.Add(new Gato("Luna", "Siamés"));
            _animalesDisponibles.Add(new Perro("Milo", "Pug"));

            _personasRegistradas.Add(new Persona("Iago Romero", "12345678"));
            _personasRegistradas.Add(new Persona("Ana Gómez", "87654321"));
        }

        public void MenuPrincipal()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("CENTRO DE ADOPCIÓN DE MASCOTAS");
                Console.WriteLine("1. Mostrar animales disponibles");
                Console.WriteLine("2. Registrar nueva persona");
                Console.WriteLine("3. Adoptar una mascota");
                Console.WriteLine("4. Mostrar adoptantes y sus mascotas");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        MostrarAnimales();
                        break;
                    case "2":
                        RegistrarPersona();
                        break;
                    case "3":
                        ProcesarAdopcion();
                        break;
                    case "4":
                        MostrarAdoptantes();
                        break;
                    case "5":
                        salir = true;
                        Console.WriteLine("Gracias por visitar el centro de adopción");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void MostrarAnimales()
        {
            Console.WriteLine("Animales Disponibles para Adopción");
            if (_animalesDisponibles.Count == 0)
            {
                Console.WriteLine("No hay animales disponibles en este momento, todos fueron adoptados");
            }
            else
            {
                for (int i = 0; i < _animalesDisponibles.Count; i++)
                {
                    var animal = _animalesDisponibles[i];
                    Console.Write($"[{i + 1}] Tipo: {animal.GetType().Name} | Nombre: {animal.Nombre} | Raza: {animal.Raza} | Sonido: ");
                    animal.HacerSonido();
                    Console.WriteLine();
                }
            }
            Console.WriteLine("\nPresione cualquier tecla para volver...");
            Console.ReadKey();
        }

        private void RegistrarPersona()
        {
            Console.WriteLine("Registrar Nueva Persona");
            Console.Write("Ingrese el nombre completo: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese el DNI: ");
            string dni = Console.ReadLine();

            if (_personasRegistradas.Exists(p => p.Dni == dni))
            {
                Console.WriteLine("\nError: Ya existe una persona registrada con ese DNI.");
            }
            else if (!string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(dni))
            {
                _personasRegistradas.Add(new Persona(nombre, dni));
                Console.WriteLine("\n¡Persona registrada con éxito!");
            }
            else
            {
                Console.WriteLine("\nError: Los datos no pueden estar vacíos.");
            }

            Console.WriteLine("\nPresione cualquier tecla para volver...");
            Console.ReadKey();
        }

        private void ProcesarAdopcion()
        {
            Console.WriteLine("Procesar Adopción");

            if (_personasRegistradas.Count == 0 || _animalesDisponibles.Count == 0)
            {
                Console.WriteLine("Debe haber al menos una persona registrada y un animal disponible para adoptar.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Seleccione el adoptante por DNI:");
            foreach (var p in _personasRegistradas)
            {
                Console.WriteLine($"- {p.Nombre} (DNI: {p.Dni})");
            }
            Console.Write("\nIngrese el DNI del adoptante: ");
            string dniBuscar = Console.ReadLine();

            Persona adoptante = _personasRegistradas.Find(p => p.Dni == dniBuscar);

            if (adoptante == null)
            {
                Console.WriteLine("\nError: La persona con el DNI ingresado no está registrada.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nSeleccione el animal por número:");
            for (int i = 0; i < _animalesDisponibles.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {_animalesDisponibles[i].Nombre} ({_animalesDisponibles[i].GetType().Name})");
            }
            Console.Write("\nIngrese el número de la mascota elegida: ");

            if (!int.TryParse(Console.ReadLine(), out int indice) || indice < 1 || indice > _animalesDisponibles.Count)
            {
                Console.WriteLine("\nError: Selección de animal inválida.");
                Console.ReadKey();
                return;
            }

            Animal animalElegido = _animalesDisponibles[indice - 1];

            adoptante.AdoptarAnimal(animalElegido);
            _animalesDisponibles.Remove(animalElegido);

            Console.WriteLine($"\nfelicidades {adoptante.Nombre} adoptaste a {animalElegido.Nombre}.");
            Console.ReadKey();
        }

        private void MostrarAdoptantes()
        {
            Console.WriteLine("Listado de Adoptantes y sus Mascotas");
            if (_personasRegistradas.Count == 0)
            {
                Console.WriteLine("No hay personas registradas en el sistema.");
            }
            else
            {
                foreach (var persona in _personasRegistradas)
                {
                    Console.WriteLine($"\nAdoptante: {persona.Nombre} | DNI: {persona.Dni}");
                    Console.WriteLine(new string('-', 45));

                    if (persona.MascotasAdoptadas.Count == 0)
                    {
                        Console.WriteLine("No ha adoptado ninguna mascota todavia");
                    }
                    else
                    {
                        foreach (var mascota in persona.MascotasAdoptadas)
                        {
                            Console.WriteLine($"  > [{mascota.GetType().Name}] Nombre: {mascota.Nombre} | Raza: {mascota.Raza}");
                        }
                    }
                }
            }
            Console.WriteLine("\nPresione cualquier tecla para volver...");
            Console.ReadKey();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Refugio refugio = new Refugio();
            refugio.MenuPrincipal();
        }
    }
}