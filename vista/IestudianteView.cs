using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using UniversidadApp.Modelos;


namespace UniversidadApp.vista
{
    public interface  IestudianteView
    {
        void MostrarEstudiante(List<Estudiante> estudiantes);
        void MostrarError(string mensaje);
   
        
    }
}
