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

namespace IA_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;
            string edad = txtEdad.Text;
            string telefono = txtTelefono.Text;
            string estatura = txtEstatura.Text;
            string genero = rbMasculino.Checked ? "Masculino" : rbFemenino.Checked ? "Femenino" : "";

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(edad) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(estatura) ||
                string.IsNullOrWhiteSpace(genero))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Guardar en archivo TXT (se crea en la misma carpeta del .exe)
            using (StreamWriter sw = new StreamWriter("registro.txt", true))
            {
                sw.WriteLine($"Nombre: {nombre}");
                sw.WriteLine($"Apellidos: {apellidos}");
                sw.WriteLine($"Edad: {edad}");
                sw.WriteLine($"Teléfono: {telefono}");
                sw.WriteLine($"Estatura: {estatura}");
                sw.WriteLine($"Género: {genero}");
                sw.WriteLine(new string('=', 40));
            }

            MessageBox.Show("Datos guardados en registro.txt", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
    }
}
