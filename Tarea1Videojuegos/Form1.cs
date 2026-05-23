
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TareaParadigmasVideojuegos
{
    public partial class Form1 : Form
    {
        List<Videojuego> juegos = new List<Videojuego>();

        public Form1()
        {
            InitializeComponent();
        }
        private void Mostrar(List<Videojuego> lista)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add("VIDEOJUEGOS DANI'S STORE");
            listBox1.Items.Add("");

            foreach (var j in lista)
            {
                listBox1.Items.Add(j.ToString());
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Videojuego v = new Videojuego();

            v.Codigo = txtCodigo.Text;
            v.Nombre = txtNombre.Text;
            v.Anio = txtAnio.Text;
            v.Consola = txtConsola.Text;
            v.Precio = double.Parse(txtPrecio.Text);
            juegos.Add(v);

            Mostrar(juegos);
        }

        private void btnBuscarNombre_Click(object sender, EventArgs e)
        {
            var encontrados = juegos
                .Where(x => x.Nombre.ToLower().Contains(txtBuscarNombre.Text.ToLower()))
                .ToList();

            Mostrar(encontrados);
        }

        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            var encontrados = juegos
                .Where(x => x.Codigo.ToLower().Contains(txtBuscarCodigo.Text.ToLower()))
                .ToList();

            Mostrar(encontrados);
        }

        private void btnMayorMenor_Click(object sender, EventArgs e)
        {
            var ordenados = juegos.OrderByDescending(x => x.Precio).ToList();
            Mostrar(ordenados);
        }

        private void btnMenorMayor_Click(object sender, EventArgs e)
        {
            var ordenados = juegos.OrderBy(x => x.Precio).ToList();
            Mostrar(ordenados);
        }

        private void btnMayor1000_Click(object sender, EventArgs e)
        {
            var filtrados = juegos.Where(x => x.Precio > 1000).ToList();
            Mostrar(filtrados);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var juego = juegos.FirstOrDefault(x => x.Codigo == txtEliminar.Text);

            if (juego != null)
            {
                juegos.Remove(juego);
            }

            Mostrar(juegos);
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            var ordenados = juegos.OrderBy(x => x.Nombre).ToList();
            Mostrar(ordenados);
        }
    }
}
