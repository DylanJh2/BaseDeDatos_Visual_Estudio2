using UniversidadApp.Modelos;
using UniversidadApp.Presentadores;
using UniversidadApp.Repository;
using UniversidadApp.vista;

namespace UniversidadApp
{
    public partial class Form1 : Form, IestudianteView
    {
        private EstudiantesPresentadores _presenter;
        public Form1(IEstudianteRepository repository)
        {
            InitializeComponent();
            _presenter = new EstudiantesPresentadores(this, repository);

        }
        private void btnCargar_Click_1(object? sender, EventArgs e)
        {
            _presenter.CargarEstudiantes();
        }
        public void MostrarEstudiante(List<Estudiante> estudiantes)
        {
            dvgEstudiantes.DataSource = null;
            dvgEstudiantes.DataSource = estudiantes;
        }
        public void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }
}
