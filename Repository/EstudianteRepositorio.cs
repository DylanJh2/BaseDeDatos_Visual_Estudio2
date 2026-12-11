using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using Microsoft.Data.SqlClient;
using UniversidadApp.Modelos;
namespace UniversidadApp.Repository
{
    public class EstudianteRepositorio : IEstudianteRepository
    {
        private readonly string _connString;
        public EstudianteRepositorio(string connString)
        {
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new ArgumentException("La cadena de conexion no puede estar vacia.", nameof(connString));
            }
            _connString = connString;
        }
         public List<Estudiante> obtenerTodos()
        {
            List<Estudiante> Lista = new List<Estudiante>();

            using (SqlConnection conexion = new SqlConnection(_connString))
            {
                string query = "Select id, Nombre, Apellido, Correo FROM Estudiante";
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Lista.Add(new Estudiante
                            {
                                id = (int)reader["Id"],
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["correo"].ToString(),
                            });
                        
                        }
                    
                    }
                }
                
            }
            return Lista;  
        }

        public List<Estudiante> BuscarPorNombre(string filtro)
        {
            throw new NotImplementedException();
        }

        public int Insertar(Estudiante estudiante)
        {
            throw new NotImplementedException();
        }

        
        
    }
}
