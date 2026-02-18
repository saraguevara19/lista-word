using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Xceed.Words.NET;
using static System.Net.WebRequestMethods;

namespace lista_word
{
    public partial class Form1 : Form
    {
        private List<string> indicePalabras = new List<string>();
        private string rutaArchivo = "datos.txt";
        public Form1()
        {
            InitializeComponent();
            CargarIndiceDesdeArchivo();
            ActualizarGrid();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            string palabraABuscar = textBox1.Text.Trim();

            // Buscamos en el índice (memoria), que es mucho más rápido que leer el archivo
            int posicion = indicePalabras.IndexOf(palabraABuscar);

            if (posicion != -1)
            {
                MessageBox.Show($"¡Encontrado! '{palabraABuscar}' está en el índice: {posicion}");

                // Seleccionar la fila en el DataGridView
                dataGridView1.ClearSelection();
                dataGridView1.Rows[posicion].Selected = true;
            }
            else
            {
                MessageBox.Show("La palabra no existe en el archivo o a sido eliminada.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnelimina_Click(object sender, EventArgs e)
        {
            //Verificar si el usuario seleccionó una fila en el DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtener el índice de la fila seleccionada
                int filaAELiminar = dataGridView1.SelectedRows[0].Index;

                // Confirmación rápida (opcional pero recomendada)
                DialogResult respuesta = MessageBox.Show("¿Seguro que quieres eliminar este registro?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    // 2. Eliminar del índice en memoria (la lista)
                    indicePalabras.RemoveAt(filaAELiminar);

                    // 3. Guardar los cambios en el archivo físico (.txt)
                    // Esto "sobreescribe" el archivo con la lista actualizada
                    System.IO.File.WriteAllLines(rutaArchivo, indicePalabras);

                    // 4. Refrescar la pantalla
                    ActualizarGrid();

                    MessageBox.Show("Palabra eliminada del índice correctamente.");
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila completa en la tabla.");
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            indicePalabras.Clear();
            if (System.IO.File.Exists(rutaArchivo)) System.IO.File.Delete(rutaArchivo);
            MessageBox.Show("se limpiara todo correctamente.");
            ActualizarGrid();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            if (indicePalabras.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar. El índice está vacío.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salimos del método para que no intente crear un archivo vacío
            }

            try
            {
                // 2. Si tiene datos, procedemos a guardar
                System.IO.File.WriteAllLines(rutaArchivo, indicePalabras);
                MessageBox.Show("Se ha guardado el índice correctamente.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar: {ex.Message}");
            }

        }
        private void ActualizarGrid()
        {
            dataGridView1.DataSource = null; // Limpiar
            dataGridView1.DataSource = indicePalabras.Select(x => new { Palabra = x }).ToList();
        }
        private void CargarIndiceDesdeArchivo()
        {
            if (System.IO.File.Exists(rutaArchivo))
            {
                // En lugar de File.ReadAllLines...
                indicePalabras = System.IO.File.ReadAllLines(rutaArchivo).ToList();
            }
        }

        private void btnCargarArchivos_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Configurar para que apunte al Escritorio por defecto
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                openFileDialog.Filter = "Documentos (*.txt;*.docx)|*.txt;*.docx|Todos los archivos (*.*)|*.*";
                openFileDialog.Multiselect = true; // Permitir seleccionar varios archivos a la vez

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string archivo in openFileDialog.FileNames)
                    {
                        ExtraerPalabrasDeArchivo(archivo);
                    }

                    // Refrescar la tabla y guardar automáticamente
                    ActualizarGrid();
                    System.IO.File.WriteAllLines(rutaArchivo, indicePalabras);
                    MessageBox.Show("Archivos procesados e indexados correctamente.");
                }
            }
        }


                private void ExtraerPalabrasDeArchivo(string ruta)
        { 
            string extension = Path.GetExtension(ruta).ToLower();
            string contenido = "";

            try
            {
                if (extension == ".txt")
                {
                    contenido = System.IO.File.ReadAllText(ruta);
                }
                else if (extension == ".docx")
                {
                    using (DocX document = DocX.Load(ruta))
                    {
                        contenido = document.Text;
                    }
                }

                // Separar el texto en palabras eliminando signos de puntuación
                char[] separadores = { ' ', '\r', '\n', ',', '.', ';', ':', '(', ')', '?' };
                string[] palabras = contenido.Split(separadores, StringSplitOptions.RemoveEmptyEntries);

                foreach (string p in palabras)
                {
                    string palabraLimpia = p.Trim().ToLower();
                    // Evitar duplicados en el índice si lo deseas
                    if (!indicePalabras.Contains(palabraLimpia))
                    {
                        indicePalabras.Add(palabraLimpia);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer {Path.GetFileName(ruta)}: {ex.Message}");
            }
        
        }

    
    }

}
