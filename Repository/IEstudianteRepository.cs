using System;
using System.Collections.Generic;
using System.Text;
using UniversidadApp.Modelos;

namespace UniversidadApp.Repository
{
    public interface IEstudianteRepository
    {
        List<Estudiante> obtenerTodos();
        List<Estudiante> BuscarPorNombre(string filtro);
        int Insertar(Estudiante estudiante);
    }
}
