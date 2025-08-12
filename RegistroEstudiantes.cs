namespace Tarea_WinForms
{
    public partial class RegistroEstudiantes : Form
    {
        public List<Estudiantes> estudiantes = new List<Estudiantes> { };
        public RegistroEstudiantes()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("El campo Nombre no puede estar vacio");
                return;
            }
            if (tbCarnet.Text == "")
            {
                MessageBox.Show("El campo Carnet no puede estar vacio");
                return;
            }
            if (!int.TryParse(tbCarnet.Text, out int carnet))
            {
                MessageBox.Show("El campo Carnet solo debe contener numeros");
                return;
            }
            if (tbCarnet.Text.Length != 7)
            {
                MessageBox.Show("El campo Carnet debe tener 7 digitos");
                return;
            }
            if (cbCarrera.Text == "")
            {
                MessageBox.Show("Debe seleccionar un opción de carrera");
                return;
            }
            AgregarEstudiantes(tbNombre.Text, carnet, cbCarrera.Text);
            PublicarEstudiantes();
        }
        
        public void PublicarEstudiantes()
        {
            string nombreEstudiante = string.Join(Environment.NewLine, estudiantes.Select(estudiante => estudiante.nombre));
            string carnetEstudiante = string.Join(Environment.NewLine, estudiantes.Select(carnet => carnet.carnet));
            string carreraEstudiante = string.Join(Environment.NewLine, estudiantes.Select(carrera => carrera.carrera));

            lbListaNombres.Text = nombreEstudiante;
            lbListaCarnets.Text = carnetEstudiante;
            lbListaCarrera.Text = carreraEstudiante;
        }
        public void AgregarEstudiantes(string nombre, int carnet, string carrera)
        {
            estudiantes.Add(new Estudiantes { nombre = nombre, carnet = carnet , carrera = carrera });
        }

        public List<string> carreras = new List<string> { "", "Contaduria Publica y Auditoria", "Ingenieria en Sistemas", "Administracion", "Marketing Estrategico" };

        private void RegistroEstudiantes_Load(object sender, EventArgs e)
        {
            cbCarrera.DataSource = carreras;
        }

        private void cbCarrera_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cbCarrera.Text = "";
            tbCarnet.Text = "";
            tbNombre.Text = "";
            tbNombre.Focus();
        }
    }
}