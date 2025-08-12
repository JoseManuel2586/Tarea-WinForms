namespace Tarea_WinForms
{
    partial class RegistroEstudiantes
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbRegistroEstudiantes = new Label();
            lbNombre = new Label();
            lbCarnet = new Label();
            tbNombre = new TextBox();
            tbCarnet = new TextBox();
            cbCarrera = new ComboBox();
            lbCarrera = new Label();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            lbListaNombres = new Label();
            lbNombreEstudiante = new Label();
            lbCarnetEstudiante = new Label();
            lbCarreraEstudiante = new Label();
            lbListaCarnets = new Label();
            lbListaCarrera = new Label();
            SuspendLayout();
            // 
            // lbRegistroEstudiantes
            // 
            lbRegistroEstudiantes.AutoSize = true;
            lbRegistroEstudiantes.Font = new Font("Segoe Print", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbRegistroEstudiantes.ForeColor = SystemColors.HotTrack;
            lbRegistroEstudiantes.Location = new Point(12, 9);
            lbRegistroEstudiantes.Name = "lbRegistroEstudiantes";
            lbRegistroEstudiantes.Size = new Size(375, 61);
            lbRegistroEstudiantes.TabIndex = 0;
            lbRegistroEstudiantes.Text = "Registro Estudiantes";
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Font = new Font("Segoe Print", 9F);
            lbNombre.Location = new Point(34, 117);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(76, 26);
            lbNombre.TabIndex = 1;
            lbNombre.Text = "Nombre:";
            // 
            // lbCarnet
            // 
            lbCarnet.AutoSize = true;
            lbCarnet.Font = new Font("Segoe Print", 9F);
            lbCarnet.Location = new Point(34, 171);
            lbCarnet.Name = "lbCarnet";
            lbCarnet.Size = new Size(68, 26);
            lbCarnet.TabIndex = 2;
            lbCarnet.Text = "Carnet:";
            // 
            // tbNombre
            // 
            tbNombre.Font = new Font("Segoe Print", 9F);
            tbNombre.Location = new Point(173, 117);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(305, 34);
            tbNombre.TabIndex = 3;
            // 
            // tbCarnet
            // 
            tbCarnet.Font = new Font("Segoe Print", 9F);
            tbCarnet.Location = new Point(173, 170);
            tbCarnet.Name = "tbCarnet";
            tbCarnet.Size = new Size(151, 34);
            tbCarnet.TabIndex = 4;
            // 
            // cbCarrera
            // 
            cbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCarrera.FormattingEnabled = true;
            cbCarrera.Location = new Point(176, 233);
            cbCarrera.Name = "cbCarrera";
            cbCarrera.Size = new Size(302, 28);
            cbCarrera.TabIndex = 5;
            cbCarrera.SelectedIndexChanged += cbCarrera_SelectedIndexChanged;
            // 
            // lbCarrera
            // 
            lbCarrera.AutoSize = true;
            lbCarrera.Font = new Font("Segoe Print", 9F);
            lbCarrera.Location = new Point(34, 235);
            lbCarrera.Name = "lbCarrera";
            lbCarrera.Size = new Size(76, 26);
            lbCarrera.TabIndex = 6;
            lbCarrera.Text = "Carrera:";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(192, 255, 192);
            btnAgregar.Font = new Font("Segoe Print", 9F);
            btnAgregar.Location = new Point(764, 124);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(118, 43);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe Print", 9F);
            btnLimpiar.Location = new Point(764, 207);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(118, 43);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lbListaNombres
            // 
            lbListaNombres.AutoSize = true;
            lbListaNombres.BackColor = Color.FromArgb(255, 224, 192);
            lbListaNombres.Font = new Font("Segoe Print", 9F);
            lbListaNombres.Location = new Point(194, 387);
            lbListaNombres.Name = "lbListaNombres";
            lbListaNombres.Size = new Size(0, 26);
            lbListaNombres.TabIndex = 9;
            // 
            // lbNombreEstudiante
            // 
            lbNombreEstudiante.AutoSize = true;
            lbNombreEstudiante.BackColor = SystemColors.ActiveCaption;
            lbNombreEstudiante.Font = new Font("Segoe Print", 11F);
            lbNombreEstudiante.Location = new Point(194, 329);
            lbNombreEstudiante.Name = "lbNombreEstudiante";
            lbNombreEstudiante.Size = new Size(92, 33);
            lbNombreEstudiante.TabIndex = 10;
            lbNombreEstudiante.Text = "Nombre";
            // 
            // lbCarnetEstudiante
            // 
            lbCarnetEstudiante.AutoSize = true;
            lbCarnetEstudiante.BackColor = SystemColors.ActiveCaption;
            lbCarnetEstudiante.Font = new Font("Segoe Print", 11F);
            lbCarnetEstudiante.Location = new Point(453, 329);
            lbCarnetEstudiante.Name = "lbCarnetEstudiante";
            lbCarnetEstudiante.Size = new Size(81, 33);
            lbCarnetEstudiante.TabIndex = 11;
            lbCarnetEstudiante.Text = "Carnet";
            // 
            // lbCarreraEstudiante
            // 
            lbCarreraEstudiante.AutoSize = true;
            lbCarreraEstudiante.BackColor = SystemColors.ActiveCaption;
            lbCarreraEstudiante.Font = new Font("Segoe Print", 11F);
            lbCarreraEstudiante.Location = new Point(671, 329);
            lbCarreraEstudiante.Name = "lbCarreraEstudiante";
            lbCarreraEstudiante.Size = new Size(90, 33);
            lbCarreraEstudiante.TabIndex = 12;
            lbCarreraEstudiante.Text = "Carrera";
            // 
            // lbListaCarnets
            // 
            lbListaCarnets.AutoSize = true;
            lbListaCarnets.BackColor = Color.FromArgb(255, 224, 192);
            lbListaCarnets.Font = new Font("Segoe Print", 9F);
            lbListaCarnets.Location = new Point(453, 387);
            lbListaCarnets.Name = "lbListaCarnets";
            lbListaCarnets.Size = new Size(0, 26);
            lbListaCarnets.TabIndex = 13;
            // 
            // lbListaCarrera
            // 
            lbListaCarrera.AutoSize = true;
            lbListaCarrera.BackColor = Color.FromArgb(255, 224, 192);
            lbListaCarrera.Font = new Font("Segoe Print", 9F);
            lbListaCarrera.Location = new Point(671, 387);
            lbListaCarrera.Name = "lbListaCarrera";
            lbListaCarrera.Size = new Size(0, 26);
            lbListaCarrera.TabIndex = 14;
            // 
            // RegistroEstudiantes
            // 
            AcceptButton = btnAgregar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            CancelButton = btnLimpiar;
            ClientSize = new Size(1126, 606);
            Controls.Add(lbListaCarrera);
            Controls.Add(lbListaCarnets);
            Controls.Add(lbCarreraEstudiante);
            Controls.Add(lbCarnetEstudiante);
            Controls.Add(lbNombreEstudiante);
            Controls.Add(lbListaNombres);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(lbCarrera);
            Controls.Add(cbCarrera);
            Controls.Add(tbCarnet);
            Controls.Add(tbNombre);
            Controls.Add(lbCarnet);
            Controls.Add(lbNombre);
            Controls.Add(lbRegistroEstudiantes);
            Name = "RegistroEstudiantes";
            Text = "Registro de Estudiantes";
            Load += RegistroEstudiantes_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbRegistroEstudiantes;
        private Label lbNombre;
        private Label lbCarnet;
        private TextBox tbNombre;
        private TextBox tbCarnet;
        private ComboBox cbCarrera;
        private Label lbCarrera;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Label lbListaNombres;
        private Label lbNombreEstudiante;
        private Label lbCarnetEstudiante;
        private Label lbCarreraEstudiante;
        private Label lbListaCarnets;
        private Label lbListaCarrera;
    }
}
