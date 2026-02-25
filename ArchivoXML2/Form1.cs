using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ArchivoXML2
{
    public partial class Form1 : Form
    {
        string rutaArchivo = "datos.xml";
        public Form1()
        {
            InitializeComponent();
            InicializarXML();
            CargarXML();
        }

        private void InicializarXML()
        {
            if (File.Exists(rutaArchivo))
            {
                File.Delete(rutaArchivo);
            }

            XDocument doc = new XDocument(
                new XElement("Personas")
            );

            doc.Save(rutaArchivo);
        }

        private void CargarXML()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Edad", "Edad");

            XDocument doc = XDocument.Load(rutaArchivo);

            var personas = doc.Descendants("Persona");

            foreach (var persona in personas)
            {
                dataGridView1.Rows.Add(
                    persona.Element("ID")?.Value,
                    persona.Element("Nombre")?.Value,
                    persona.Element("Edad")?.Value
                );
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos XML (*.xml)|*.xml";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;
                CargarXML();
                MessageBox.Show("Archivo XML cargado correctamente.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            XDocument doc = new XDocument(
               new XElement("Personas",
                   from DataGridViewRow row in dataGridView1.Rows
                   where !row.IsNewRow
                   select new XElement("Persona",
                       new XElement("ID", row.Cells[0].Value?.ToString()),
                       new XElement("Nombre", row.Cells[1].Value?.ToString()),
                       new XElement("Edad", row.Cells[2].Value?.ToString())
                   )
               )
           );

            doc.Save(rutaArchivo);

            MessageBox.Show("XML guardado correctamente.");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                MessageBox.Show("Registro eliminado correctamente.");
            }
            else
            {
                MessageBox.Show("Seleccione una fila válida para eliminar.");
            }
        }
    }
}
