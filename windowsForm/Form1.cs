using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WinFormsAppNasone
{
    public partial class Form1 : Form
    {
        private string connString =  "Data Source=10.50.32.116;Initial Catalog=2iot-DHA;Persist Security Info=True;User ID=dha;Password=dha;Encrypt=False";

        public Form1()
        {
            InitializeComponent();

            // Timer già creato dal Designer → qui lo configuro
            timerRefresh.Interval = 5000;
            timerRefresh.Tick += timerRefresh_Tick;
            timerRefresh.Start();

            this.Load += Form1_Load;

            comboSezione.SelectedIndexChanged += comboSezione_SelectedIndexChanged;
            comboFiltroSensore.SelectedIndexChanged += comboFiltroSensore_SelectedIndexChanged;

            btnAggiorna.Click += btnAggiorna_Click;

            btnAggiungi.Click += BtnAggiungi_Click;
            btnModifica.Click += BtnModifica_Click;
            btnElimina.Click += BtnElimina_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboSezione.Items.Add("Persone");
            comboSezione.Items.Add("Macchine");
            comboSezione.Items.Add("Sensori");
            comboSezione.Items.Add("Storico");
            comboSezione.Items.Add("Manutenzione");

            comboSezione.SelectedIndex = 0;

            comboFiltroSensore.Items.Add("Tutti");
            comboFiltroSensore.Items.Add("Temperatura");
            comboFiltroSensore.Items.Add("Umidità");
            comboFiltroSensore.Items.Add("Pressione");
            comboFiltroSensore.Items.Add("Luminosità");
            comboFiltroSensore.Items.Add("Rumore");
            comboFiltroSensore.Items.Add("Qualità aria");
            comboFiltroSensore.Items.Add("CO2");
            comboFiltroSensore.Items.Add("GPS");

            comboFiltroSensore.SelectedIndex = 0;
        }

        private void MostraPannello(Control pannello)
        {
            panelCRUD.Visible = false;
            panelSensori.Visible = false;
            panelStorico.Visible = false;
            panelManutenzione.Visible = false;

            pannello.Visible = true;
        }

        // ---------------------------------------------------------
        // LETTURA DATI REALI
        // ---------------------------------------------------------

        private DataTable LeggiDatiReali()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM letture ORDER BY DataOra DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // ---------------------------------------------------------
        // CRUD PERSONE
        // ---------------------------------------------------------

        private void CaricaPersone()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM Persone ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            dataGridView1.DataSource = dt;
        }

        private void AggiungiPersona()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "INSERT INTO Persone (Nome) VALUES (@Nome)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaPersone();
        }

        private void ModificaPersona()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE Persone SET Nome=@Nome WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaPersone();
        }

        private void EliminaPersona()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "DELETE FROM Persone WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaPersone();
        }

        // ---------------------------------------------------------
        // CRUD MACCHINE
        // ---------------------------------------------------------

        private void CaricaMacchine()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM Macchine ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            dataGridView1.DataSource = dt;
        }

        private void AggiungiMacchina()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "INSERT INTO Macchine (Nome) VALUES (@Nome)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaMacchine();
        }

        private void ModificaMacchina()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE Macchine SET Nome=@Nome WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaMacchine();
        }

        private void EliminaMacchina()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "DELETE FROM Macchine WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            CaricaMacchine();
        }

        // ---------------------------------------------------------
        // BOTTONI CRUD
        // ---------------------------------------------------------

        private void BtnAggiungi_Click(object sender, EventArgs e)
        {
            if (comboSezione.SelectedItem.ToString() == "Persone")
                AggiungiPersona();
            else
                AggiungiMacchina();
        }

        private void BtnModifica_Click(object sender, EventArgs e)
        {
            if (comboSezione.SelectedItem.ToString() == "Persone")
                ModificaPersona();
            else
                ModificaMacchina();
        }

        private void BtnElimina_Click(object sender, EventArgs e)
        {
            if (comboSezione.SelectedItem.ToString() == "Persone")
                EliminaPersona();
            else
                EliminaMacchina();
        }

        // ---------------------------------------------------------
        // DASHBOARD SENSORI
        // ---------------------------------------------------------

        private void CaricaDashboardSensori()
        {
            var dt = LeggiDatiReali();

            dgvDatiSensore.DataSource = dt;

            // AUTOSIZE PROFESSIONALE
            dgvDatiSensore.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDatiSensore.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDatiSensore.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvDatiSensore.DefaultCellStyle.Font = new Font("Segoe UI", 11F);

            // RINOMINA COLONNE
            if (dgvDatiSensore.Columns.Contains("Temperatura"))
                dgvDatiSensore.Columns["Temperatura"].HeaderText = "Temperatura (°C)";
            if (dgvDatiSensore.Columns.Contains("Umidita"))
                dgvDatiSensore.Columns["Umidita"].HeaderText = "Umidità (%)";
            if (dgvDatiSensore.Columns.Contains("QualitaAria"))
                dgvDatiSensore.Columns["QualitaAria"].HeaderText = "Qualità Aria";
            if (dgvDatiSensore.Columns.Contains("Rumore"))
                dgvDatiSensore.Columns["Rumore"].HeaderText = "Rumore (dB)";
            if (dgvDatiSensore.Columns.Contains("Luminosita"))
                dgvDatiSensore.Columns["Luminosita"].HeaderText = "Luminosità (lx)";
            if (dgvDatiSensore.Columns.Contains("CO2"))
                dgvDatiSensore.Columns["CO2"].HeaderText = "CO₂ (ppm)";
            if (dgvDatiSensore.Columns.Contains("Pressione"))
                dgvDatiSensore.Columns["Pressione"].HeaderText = "Pressione (hPa)";
            if (dgvDatiSensore.Columns.Contains("DataOra"))
                dgvDatiSensore.Columns["DataOra"].HeaderText = "Data e Ora";

            AggiornaGraficoSensori(dt, comboFiltroSensore.SelectedItem.ToString());
        }

        private void AggiornaGraficoSensori(DataTable dt, string filtro)
        {
            chartSensore.Series.Clear();

            chartSensore.ChartAreas[0].AxisY.Minimum = Double.NaN;
            chartSensore.ChartAreas[0].AxisY.Maximum = Double.NaN;

            if (filtro == "Tutti" || filtro == "GPS")
                return;

            var serie = new Series(filtro);
            serie.ChartType = SeriesChartType.Line;
            serie.BorderWidth = 2;
            serie.XValueType = ChartValueType.DateTime;

            string colonna = filtro switch
            {
                "Temperatura" => "Temperatura",
                "Umidità" => "Umidita",
                "Pressione" => "Pressione",
                "Luminosità" => "Luminosita",
                "Rumore" => "Rumore",
                "Qualità aria" => "QualitaAria",
                "CO2" => "CO2",
                _ => ""
            };

            if (colonna == "")
                return;

            foreach (DataRow r in dt.Rows)
            {
                if (r[colonna] != DBNull.Value)
                {
                    double valore = Convert.ToDouble(r[colonna]);
                    DateTime data = Convert.ToDateTime(r["DataOra"]);
                    serie.Points.AddXY(data, valore);
                }
            }

            chartSensore.Series.Add(serie);
        }

        private void comboFiltroSensore_SelectedIndexChanged(object sender, EventArgs e)
        {
            CaricaDashboardSensori();
        }

        // ---------------------------------------------------------
        // NAVIGAZIONE
        // ---------------------------------------------------------

        private void comboSezione_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboSezione.SelectedItem?.ToString())
            {
                case "Persone":
                    MostraPannello(panelCRUD);
                    CaricaPersone();
                    break;

                case "Macchine":
                    MostraPannello(panelCRUD);
                    CaricaMacchine();
                    break;

                case "Sensori":
                    MostraPannello(panelSensori);
                    CaricaDashboardSensori();
                    break;

                case "Storico":
                    MostraPannello(panelStorico);
                    dgvStorico.DataSource = LeggiDatiReali();
                    break;

                case "Manutenzione":
                    MostraPannello(panelManutenzione);
                    break;
            }
        }

        private void btnAggiorna_Click(object sender, EventArgs e)
        {
            timerRefresh_Tick(null, null);
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            if (comboSezione.SelectedItem?.ToString() == "Sensori")
                CaricaDashboardSensori();

            if (comboSezione.SelectedItem?.ToString() == "Storico")
                dgvStorico.DataSource = LeggiDatiReali();
        }
    }
}
