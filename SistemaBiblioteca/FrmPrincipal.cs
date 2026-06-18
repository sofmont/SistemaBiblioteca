using Newtonsoft.Json;
using SistemaBiblioteca.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    public partial class FrmPrincipal : Form
    {
        Biblioteca biblioteca = new Biblioteca();

        string archivo = "prestamos.json";
        public FrmPrincipal()
        {
            InitializeComponent();
            CargarDatos();
        }
        private void GuardarDatos()
        {
            string json = JsonConvert.SerializeObject(
                biblioteca.Prestamos,
                Newtonsoft.Json.Formatting.Indented);

            File.WriteAllText(archivo, json);
        }
        private void ActualizarGrid()
        {
            dgvPrestamos.DataSource = null;

            dgvPrestamos.Rows.Clear();
            dgvPrestamos.Columns.Clear();

            dgvPrestamos.Columns.Add("Nombre", "Nombre");
            dgvPrestamos.Columns.Add("Matricula", "Matrícula");
            dgvPrestamos.Columns.Add("Titulo", "Título del Libro");
            dgvPrestamos.Columns.Add("Autor", "Autor");
            dgvPrestamos.Columns.Add("Fecha", "Fecha del Préstamo");

            foreach (Prestamo prestamo in biblioteca.Prestamos)
            {
                dgvPrestamos.Rows.Add(
                    prestamo.Persona.Nombre,
                    prestamo.Persona.Matricula,
                    prestamo.Libro.Titulo,
                    prestamo.Libro.Autor,
                    prestamo.FechaPrestamo.ToString("dd/MM/yyyy")
                );
            }
        }
        private void CargarDatos()
        {
            if (File.Exists(archivo))
            {
                string json = File.ReadAllText(archivo);

                biblioteca.Prestamos =
                    JsonConvert.DeserializeObject<List<Prestamo>>(json);

                if (biblioteca.Prestamos == null)
                {
                    biblioteca.Prestamos = new List<Prestamo>();
                }
            }

            ActualizarGrid();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Persona persona = new Persona(
                txtNombre.Text,
                txtMatricula.Text);

            Libro libro = new Libro(
                txtTitulo.Text,
                txtAutor.Text);

            Prestamo prestamo =
                new Prestamo(persona, libro);

            biblioteca.AgregarPrestamo(prestamo);

            GuardarDatos();

            ActualizarGrid();

            txtNombre.Clear();
            txtMatricula.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow == null)
                return;

            int indice = dgvPrestamos.CurrentCell.RowIndex;

            biblioteca.EliminarPrestamo(indice);

            GuardarDatos();

            ActualizarGrid();
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow == null)
                return;

            int indice = dgvPrestamos.CurrentCell.RowIndex;

            biblioteca.Prestamos[indice].Persona.Nombre =
                txtNombre.Text;

            biblioteca.Prestamos[indice].Persona.Matricula =
                txtMatricula.Text;

            biblioteca.Prestamos[indice].Libro.Titulo =
                txtTitulo.Text;

            biblioteca.Prestamos[indice].Libro.Autor =
                txtAutor.Text;

            GuardarDatos();

            ActualizarGrid();
        }

        private void dgvPrestamos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            txtNombre.Text = dgvPrestamos.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtMatricula.Text = dgvPrestamos.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtTitulo.Text = dgvPrestamos.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtAutor.Text = dgvPrestamos.Rows[e.RowIndex].Cells[3].Value.ToString();
        }
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();

            dgvPrestamos.Rows.Clear();

            foreach (Prestamo prestamo in biblioteca.Prestamos)
            {
                if (
                    prestamo.Persona.Nombre.ToLower().Contains(filtro) ||
                    prestamo.Persona.Matricula.ToLower().Contains(filtro) ||
                    prestamo.Libro.Titulo.ToLower().Contains(filtro) ||
                    prestamo.Libro.Autor.ToLower().Contains(filtro)
                   )
                {
                    dgvPrestamos.Rows.Add(
                        prestamo.Persona.Nombre,
                        prestamo.Persona.Matricula,
                        prestamo.Libro.Titulo,
                        prestamo.Libro.Autor,
                        prestamo.FechaPrestamo.ToString("dd/MM/yyyy")
                    );
                }
            }
        }
    }
}
