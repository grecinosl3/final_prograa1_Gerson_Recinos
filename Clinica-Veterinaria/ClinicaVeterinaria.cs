using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinica_Veterinaria
{
    public class ClinicaVeterinaria
    {
        private SqlConnection _connection;

        public List<Mascota> ListaMascotas { get; set; }

        public ClinicaVeterinaria(string cadenaConexion)
        {
            _connection = new SqlConnection(cadenaConexion);
            ListaMascotas = new List<Mascota>();
        }

        public void RegistrarMascota(Mascota mascota)
        {
            try
            {
                _connection.Open();
                string sql = "INSERT INTO Mascotas (Nombre, Tipo, Edad, Propietario, Peso) VALUES (@Nombre, @Tipo, @Edad, @Propietario, @Peso)";
                _connection.Execute(sql, mascota);

                ListaMascotas.Add(mascota);
                Console.WriteLine("La mascota ha sido registrada en el sistema.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                _connection.Close();
            }
        }

        public List<Mascota> ObtenerMascotas()
        {
            try
            {
                _connection.Open();
                string sql = "SELECT Nombre, Tipo, Edad, Propietario, Peso FROM Mascotas";
                ListaMascotas = _connection.Query<Mascota>(sql).ToList();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                _connection.Close();
            }
            return ListaMascotas;
        }

        public List<Mascota> BuscarPorNombre(string nombreBuscar)
        {
            ObtenerMascotas();
            List<Mascota> encontradas = new List<Mascota>();

            foreach (Mascota m in ListaMascotas)
            {
                if (m.Nombre.Contains(nombreBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    encontradas.Add(m);
                }
            }
            return encontradas;
        }

        public Mascota ObtenerMasPesada()
        {
            ObtenerMascotas();
            if (ListaMascotas.Count == 0) return null;

            Mascota masPesada = ListaMascotas[0];
            foreach (Mascota m in ListaMascotas)
            {
                if (m.Peso > masPesada.Peso)
                {
                    masPesada = m;
                }
            }
            return masPesada;
        }
    }
}
