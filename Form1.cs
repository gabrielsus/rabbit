using RestSharp;
using RestSharp.Serializers.Json;
using System;
using System.Windows.Forms.VisualStyles;

namespace Rabbit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            rt1.Clear();
            var list = new List<int>();

            // 1. Recorremos la grilla para extraer las matrículas
            foreach (var item in dataGridView1.Rows)
            {
                if (item is DataGridViewRow row && row.Cells[0].Value != null)
                {
                    list.Add(Convert.ToInt32(row.Cells[0].Value));
                }
            }

            // 2. Procesamos cada matrícula de forma asíncrona
            foreach (var matricula in list)
            {
                Administrador administ = await ObtenerAdministradorPorMatriculaAsync(matricula);

                if (administ != null)
                {
                    rt1.AppendText($"Administrador encontrado: {administ.nombre}, Matrícula: {administ.matricula}, Banco: {administ.nombre_banco}\r\n");
                }
                else
                {
                    rt1.AppendText($"No se encontró administrador con matrícula: {matricula}\r\n");
                }
            }
            MessageBox.Show("Consulta finalizada.","RPA",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private async Task<Administrador> ObtenerAdministradorPorMatriculaAsync(int matricula)
        {
            // Configuramos el cliente forzando el uso de System.Text.Json para una deserialización limpia
            var options = new RestClientOptions("http://localhost:8000");
            using var client = new RestClient(options, configureSerialization: s => s.UseSystemTextJson());

            // Asegurate de que la ruta coincida exactamente con tu URL de Django
            var request = new RestRequest($"/api/administrador_matricula/{matricula}/", Method.Get);

            try
            {
                var response = await client.ExecuteAsync<Administrador>(request);

                if (response.IsSuccessful && response.Data != null)
                {
                    return response.Data; // Devuelve el objeto ya mapeado con todos sus datos
                }
            }
            catch (Exception ex)
            {
                // Si hay un error de red o de parsing, podés registrarlo acá
                Console.WriteLine($"Error al consultar la matrícula {matricula}: {ex.Message}");
            }

            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
