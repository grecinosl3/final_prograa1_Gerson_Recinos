using System;
using System.Collections.Generic;
using Clinica_Veterinaria;

namespace Veterinaria.App
{
    class Program
    {
        const string Cadena_Conexion = @"Server=.\SQLEXPRESS;Database=DBCLINICA_VETERINARIA;Trusted_Connection=True;TrustServerCertificate=True;";

        static ClinicaVeterinaria bd = new ClinicaVeterinaria(Cadena_Conexion);

        static void Main(string[] args)
        {
            List<Mascota> mascotas = new List<Mascota>();

            Console.WriteLine("Sistema de gestión de mascotas - Clínica Veterinaria");

            while (true)
            {
                Console.WriteLine("");
                Console.WriteLine("----- MENU PRINCIPAL -----");
                Console.WriteLine("Desea ingresar al sistema s/n");
                string opcion = Console.ReadLine();

                if (opcion == "s")
                {
                    Console.WriteLine("1. Registrar Mascota");
                    Console.WriteLine("2. Listar Mascotas");
                    Console.WriteLine("3. Buscar Mascota por Nombre");
                    Console.WriteLine("4. Mostrar Mascota con Mayor Peso");
                    Console.WriteLine("5. Salir");
                    string opcionMenu = Console.ReadLine();

                    switch (opcionMenu)
                    {
                        case "1":
                            Console.WriteLine("Ingrese el nombre de la mascota");
                            string nombre = Console.ReadLine();

                            Console.WriteLine("Ingrese el tipo (Perro, Gato, etc.)");
                            string tipo = Console.ReadLine();

                            Console.WriteLine("Ingrese la edad");
                            int edad = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese el propietario");
                            string propietario = Console.ReadLine();

                            Console.WriteLine("Ingrese el peso");
                            double peso = double.Parse(Console.ReadLine());

                            Mascota nuevaMascota = new Mascota
                            {
                                Nombre = nombre,
                                Tipo = tipo,
                                Edad = edad,
                                Propietario = propietario,
                                Peso = peso
                            };

                            bd.RegistrarMascota(nuevaMascota);
                            break;

                        case "2":
                            mascotas = bd.ObtenerMascotas();
                            foreach (Mascota m in mascotas)
                            {
                                Console.WriteLine(m.Nombre + " " + m.Tipo + " " + m.Edad + " " + m.Propietario + " " + m.Peso);
                            }
                            break;

                        case "3":
                            Console.WriteLine("Ingrese el nombre a buscar");
                            string nombreBuscar = Console.ReadLine();

                            mascotas = bd.BuscarPorNombre(nombreBuscar);
                            foreach (Mascota m in mascotas)
                            {
                                Console.WriteLine(m.Nombre + " " + m.Tipo + " " + m.Edad + " " + m.Propietario + " " + m.Peso);
                            }
                            break;

                        case "4":
                            Mascota masPesada = bd.ObtenerMasPesada();
                            if (masPesada != null)
                            {
                                Console.WriteLine("La mascota mas pesada es: " + masPesada.Nombre + " con un peso de: " + masPesada.Peso);
                            }
                            else
                            {
                                Console.WriteLine("No hay mascotas registradas");
                            }
                            break;

                        case "5":
                            return;

                        default:
                            Console.WriteLine("Opcion no valida");
                            break;
                    }
                }
                else if (opcion == "n")
                {
                    Console.WriteLine("Gracias por usar el sistema");
                    return;
                }
                else
                {
                    Console.WriteLine("Opcion no valida");
                }
            }
        }
    }
}