using System;
using System.Collections.Generic;
using System.Text;
using UniversidadApp.Modelos;
using UniversidadApp.Repository;
using UniversidadApp.vista;


namespace UniversidadApp.Presentadores
{
    public class EstudiantesPresentadores
    {
        private IestudianteView _vista;
        private IEstudianteRepository _repository;
        public EstudiantesPresentadores(IestudianteView vista, IEstudianteRepository repository)
        {
            _vista = vista ?? throw new ArgumentNullException(nameof(vista));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }
    public void CargarEstudiantes()
        {
            try
            {
                List<Estudiante> lista = _repository.obtenerTodos();
                _vista.MostrarEstudiante(lista);

            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrio un error: " + ex.Message);
            }
        }
    }
}

