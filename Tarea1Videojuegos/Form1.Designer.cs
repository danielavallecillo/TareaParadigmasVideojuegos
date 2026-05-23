
namespace TareaParadigmasVideojuegos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.txtConsola = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();

            this.txtBuscarNombre = new System.Windows.Forms.TextBox();
            this.txtBuscarCodigo = new System.Windows.Forms.TextBox();
            this.txtEliminar = new System.Windows.Forms.TextBox();

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnMayorMenor = new System.Windows.Forms.Button();
            this.btnMenorMayor = new System.Windows.Forms.Button();
            this.btnMayor1000 = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscarNombre = new System.Windows.Forms.Button();
            this.btnBuscarCodigo = new System.Windows.Forms.Button();

            this.listBox1 = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Text = "TareaParadigmasVideojuegos";

            int y = 30;

            this.txtCodigo.Location = new System.Drawing.Point(30, y);
            this.txtCodigo.Size = new System.Drawing.Size(200, 25);
            this.txtCodigo.PlaceholderText = "Codigo";

            y += 45;
            this.txtNombre.Location = new System.Drawing.Point(30, y);
            this.txtNombre.Size = new System.Drawing.Size(200, 25);
            this.txtNombre.PlaceholderText = "Nombre";

            y += 45;
            this.txtAnio.Location = new System.Drawing.Point(30, y);
            this.txtAnio.Size = new System.Drawing.Size(200, 25);
            this.txtAnio.PlaceholderText = "Anio";

            y += 45;
            this.txtConsola.Location = new System.Drawing.Point(30, y);
            this.txtConsola.Size = new System.Drawing.Size(200, 25);
            this.txtConsola.PlaceholderText = "Consola";

            y += 45;
            this.txtPrecio.Location = new System.Drawing.Point(30, y);
            this.txtPrecio.Size = new System.Drawing.Size(200, 25);
            this.txtPrecio.PlaceholderText = "Precio";

            this.txtBuscarNombre.Location = new System.Drawing.Point(270, 30);
            this.txtBuscarNombre.Size = new System.Drawing.Size(220, 25);
            this.txtBuscarNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarNombre.PlaceholderText = "Buscar por nombre";

            this.btnBuscarNombre.Location = new System.Drawing.Point(270, 65);
            this.btnBuscarNombre.Size = new System.Drawing.Size(220, 45);
            this.btnBuscarNombre.Text = "Buscar por nombre";
            this.btnBuscarNombre.BackColor = System.Drawing.Color.Pink;
            this.btnBuscarNombre.Click += new System.EventHandler(this.btnBuscarNombre_Click);

            this.txtBuscarCodigo.Location = new System.Drawing.Point(270, 140);
            this.txtBuscarCodigo.Size = new System.Drawing.Size(220, 25);
            this.txtBuscarCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarCodigo.PlaceholderText = "Buscar por codigo";

            this.btnBuscarCodigo.Location = new System.Drawing.Point(270, 175);
            this.btnBuscarCodigo.Size = new System.Drawing.Size(220, 45);
            this.btnBuscarCodigo.Text = "Buscar por codigo";
            this.btnBuscarCodigo.BackColor = System.Drawing.Color.Pink;
            this.btnBuscarCodigo.Click += new System.EventHandler(this.btnBuscarCodigo_Click);

            int bx = 530;
            int by = 30;

            System.Drawing.Size btn = new System.Drawing.Size(350, 50);

            this.btnGuardar.Location = new System.Drawing.Point(bx, by);
            this.btnGuardar.Size = btn;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.BackColor = System.Drawing.Color.Pink;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            by += 60;
            this.btnOrdenar.Location = new System.Drawing.Point(bx, by);
            this.btnOrdenar.Size = btn;
            this.btnOrdenar.Text = "Ordenar";
            this.btnOrdenar.BackColor = System.Drawing.Color.Pink;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);

            by += 60;
            this.btnMayorMenor.Location = new System.Drawing.Point(bx, by);
            this.btnMayorMenor.Size = btn;
            this.btnMayorMenor.Text = "Videojuego de mayor precio a menor";
            this.btnMayorMenor.BackColor = System.Drawing.Color.Pink;
            this.btnMayorMenor.Click += new System.EventHandler(this.btnMayorMenor_Click);

            by += 60;
            this.btnMenorMayor.Location = new System.Drawing.Point(bx, by);
            this.btnMenorMayor.Size = btn;
            this.btnMenorMayor.Text = "Videojuego de menor precio a mayor";
            this.btnMenorMayor.BackColor = System.Drawing.Color.Pink;
            this.btnMenorMayor.Click += new System.EventHandler(this.btnMenorMayor_Click);

            by += 60;
            this.btnMayor1000.Location = new System.Drawing.Point(bx, by);
            this.btnMayor1000.Size = btn;
            this.btnMayor1000.Text = "Videojuegos con precio mayor a L. 1000";
            this.btnMayor1000.BackColor = System.Drawing.Color.Pink;
            this.btnMayor1000.Click += new System.EventHandler(this.btnMayor1000_Click);

            this.txtEliminar.Location = new System.Drawing.Point(30, 360);
            this.txtEliminar.Size = new System.Drawing.Size(200, 25);
            this.txtEliminar.PlaceholderText = "Eliminar por codigo";

            this.btnEliminar.Location = new System.Drawing.Point(30, 400);
            this.btnEliminar.Size = new System.Drawing.Size(200, 50);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.BackColor = System.Drawing.Color.Pink;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.listBox1.Location = new System.Drawing.Point(30, 500);
            this.listBox1.Size = new System.Drawing.Size(1000, 150);
            this.listBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listBox1.ForeColor = System.Drawing.Color.DeepPink;

            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.txtConsola);
            this.Controls.Add(this.txtPrecio);

            this.Controls.Add(this.txtBuscarNombre);
            this.Controls.Add(this.btnBuscarNombre);

            this.Controls.Add(this.txtBuscarCodigo);
            this.Controls.Add(this.btnBuscarCodigo);

            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.btnMayorMenor);
            this.Controls.Add(this.btnMenorMayor);
            this.Controls.Add(this.btnMayor1000);

            this.Controls.Add(this.txtEliminar);
            this.Controls.Add(this.btnEliminar);

            this.Controls.Add(this.listBox1);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.TextBox txtConsola;
        private System.Windows.Forms.TextBox txtPrecio;

        private System.Windows.Forms.TextBox txtBuscarNombre;
        private System.Windows.Forms.TextBox txtBuscarCodigo;
        private System.Windows.Forms.TextBox txtEliminar;

        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnMayorMenor;
        private System.Windows.Forms.Button btnMenorMayor;
        private System.Windows.Forms.Button btnMayor1000;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscarNombre;
        private System.Windows.Forms.Button btnBuscarCodigo;

        private System.Windows.Forms.ListBox listBox1;
    }
}
