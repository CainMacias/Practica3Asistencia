using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Practica3Asistencia
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;user=usuario;password=root123;database=basedatos;";

        public Form1()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }

        // ── AL CARGAR EL FORM ────────────────────────────────────────────
        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker.Value = DateTime.Today;
            ConfigurarDataGridView();
            CargarAlumnos();
        }

        // ── CONFIGURAR COLUMNAS DEL GRID ─────────────────────────────────
        private void ConfigurarDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Matrícula",
                DataPropertyName = "matricula",
                Width = 100,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Nombre",
                DataPropertyName = "nombre",
                Width = 120,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Apellido Paterno",
                DataPropertyName = "apPat",
                Width = 130,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Apellido Materno",
                DataPropertyName = "apMat",
                Width = 130,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn()
            {
                HeaderText = "Asistencia",
                DataPropertyName = "asistio",
                Width = 80
            });
        }

        // ── CARGAR ALUMNOS DEL DÍA ───────────────────────────────────────
        private void CargarAlumnos()
        {
            string fecha = dateTimePicker.Value.ToString("yyyy-MM-dd");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT a.matricula, a.nombre, a.apPat, a.apMat,
                               IFNULL(ast.asistio, 0) AS asistio
                        FROM Alumnos a
                        LEFT JOIN Asistencia ast 
                               ON a.matricula = ast.matricula 
                              AND ast.fecha = @fecha
                        ORDER BY a.apPat, a.apMat";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@fecha", fecha);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alumnos: " + ex.Message);
            }
        }

        // ── BUSCAR POR MATRÍCULA ─────────────────────────────────────────
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BuscarPorMatricula();
        }

        private void BuscarPorMatricula()
        {
            string matricula = txtMatricula.Text.Trim();
            string fecha = dateTimePicker.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(matricula))
            {
                CargarAlumnos();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT a.matricula, a.nombre, a.apPat, a.apMat,
                               IFNULL(ast.asistio, 0) AS asistio
                        FROM Alumnos a
                        LEFT JOIN Asistencia ast 
                               ON a.matricula = ast.matricula 
                              AND ast.fecha = @fecha
                        WHERE a.matricula = @matricula";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@fecha", fecha);
                    adapter.SelectCommand.Parameters.AddWithValue("@matricula", matricula);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No se encontró la matrícula: " + matricula);
                    else
                        dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en búsqueda: " + ex.Message);
            }
        }

        // ── IMPORTAR DESDE EXCEL ─────────────────────────────────────────
        private void btnImportar_Click(object sender, EventArgs e)
        {
            string path;
            DialogResult dr = ofdExcel.ShowDialog();
            if (dr == DialogResult.OK)
            {
                path = ofdExcel.FileName;
                ExcelPackage.License.SetNonCommercialPersonal("Cain Macias");

                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                        {
                            conn.Open();
                            int insertados = 0;
                            int omitidos = 0;

                            for (int row = 2; row <= rowCount; row++)
                            {
                                string matricula = worksheet.Cells[row, 1].Value?.ToString().Trim();
                                string apPat = worksheet.Cells[row, 2].Value?.ToString().Trim();
                                string apMat = worksheet.Cells[row, 3].Value?.ToString().Trim();
                                string nombre = worksheet.Cells[row, 4].Value?.ToString().Trim();

                                if (string.IsNullOrEmpty(matricula)) continue;

                                string checkQuery = "SELECT COUNT(*) FROM Alumnos WHERE matricula = @matricula";
                                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                                checkCmd.Parameters.AddWithValue("@matricula", matricula);
                                int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                                if (existe == 0)
                                {
                                    string insertQuery = @"INSERT INTO Alumnos (matricula, nombre, apPat, apMat) 
                                                           VALUES (@matricula, @nombre, @apPat, @apMat)";
                                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                                    insertCmd.Parameters.AddWithValue("@matricula", matricula);
                                    insertCmd.Parameters.AddWithValue("@nombre", nombre);
                                    insertCmd.Parameters.AddWithValue("@apPat", apPat);
                                    insertCmd.Parameters.AddWithValue("@apMat", apMat);
                                    insertCmd.ExecuteNonQuery();
                                    insertados++;
                                }
                                else
                                {
                                    omitidos++;
                                }
                            }

                            MessageBox.Show($"✅ Importación completa.\n" +
                                            $"Insertados: {insertados}\n" +
                                            $"Omitidos (ya existían): {omitidos}");
                            CargarAlumnos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al importar: " + ex.Message);
                    }
                }
            }
        }

        // ── GUARDAR ASISTENCIA ───────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string fecha = dateTimePicker.Value.ToString("yyyy-MM-dd");
            DataTable dt = (DataTable)dataGridView1.DataSource;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (DataRow row in dt.Rows)
                    {
                        string matricula = row["matricula"].ToString();
                        bool asistio = Convert.ToBoolean(row["asistio"]);

                        string checkQuery = "SELECT COUNT(*) FROM Asistencia WHERE matricula = @matricula AND fecha = @fecha";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@matricula", matricula);
                        checkCmd.Parameters.AddWithValue("@fecha", fecha);
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existe > 0)
                        {
                            string updateQuery = "UPDATE Asistencia SET asistio = @asistio WHERE matricula = @matricula AND fecha = @fecha";
                            MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn);
                            updateCmd.Parameters.AddWithValue("@asistio", asistio ? 1 : 0);
                            updateCmd.Parameters.AddWithValue("@matricula", matricula);
                            updateCmd.Parameters.AddWithValue("@fecha", fecha);
                            updateCmd.ExecuteNonQuery();
                        }
                        else
                        {
                            string insertQuery = "INSERT INTO Asistencia (matricula, fecha, asistio) VALUES (@matricula, @fecha, @asistio)";
                            MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                            insertCmd.Parameters.AddWithValue("@matricula", matricula);
                            insertCmd.Parameters.AddWithValue("@fecha", fecha);
                            insertCmd.Parameters.AddWithValue("@asistio", asistio ? 1 : 0);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("✅ Asistencia guardada correctamente.");
                CargarAlumnos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ── CAMBIAR FECHA ────────────────────────────────────────────────
        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            CargarAlumnos();
        }
    }
}
