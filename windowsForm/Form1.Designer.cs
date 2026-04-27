namespace WinFormsAppNasone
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

        #region Codice generato dal Designer Windows Form

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.comboSezione = new System.Windows.Forms.ComboBox();
            this.panelCRUD = new System.Windows.Forms.Panel();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.btnAggiungi = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnElimina = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            this.panelSensori = new System.Windows.Forms.Panel();
            this.comboFiltroSensore = new System.Windows.Forms.ComboBox();
            this.btnAggiorna = new System.Windows.Forms.Button();
            this.dgvDatiSensore = new System.Windows.Forms.DataGridView();
            this.chartSensore = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.panelStorico = new System.Windows.Forms.Panel();
            this.dgvStorico = new System.Windows.Forms.DataGridView();

            this.panelManutenzione = new System.Windows.Forms.Panel();
            this.dgvManutenzione = new System.Windows.Forms.DataGridView();

            this.timerRefresh = new System.Windows.Forms.Timer(this.components);   // <-- CORRETTO

            // ---------------------------------------------------------
            // COMBO SEZIONE
            // ---------------------------------------------------------
            this.comboSezione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSezione.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.comboSezione.Location = new System.Drawing.Point(20, 20);
            this.comboSezione.Size = new System.Drawing.Size(200, 30);

            // ---------------------------------------------------------
            // PANEL CRUD
            // ---------------------------------------------------------
            this.panelCRUD.Location = new System.Drawing.Point(20, 70);
            this.panelCRUD.Size = new System.Drawing.Size(760, 400);
            this.panelCRUD.Visible = false;

            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtNome.Location = new System.Drawing.Point(20, 40);
            this.txtNome.Size = new System.Drawing.Size(250, 29);

            this.lblNome.Text = "Nome:";
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblNome.Location = new System.Drawing.Point(20, 10);

            this.btnAggiungi.Text = "Aggiungi";
            this.btnAggiungi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAggiungi.Location = new System.Drawing.Point(300, 20);
            this.btnAggiungi.Size = new System.Drawing.Size(120, 40);

            this.btnModifica.Text = "Modifica";
            this.btnModifica.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnModifica.Location = new System.Drawing.Point(430, 20);
            this.btnModifica.Size = new System.Drawing.Size(120, 40);

            this.btnElimina.Text = "Elimina";
            this.btnElimina.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnElimina.Location = new System.Drawing.Point(560, 20);
            this.btnElimina.Size = new System.Drawing.Size(120, 40);

            this.dataGridView1.Location = new System.Drawing.Point(20, 100);
            this.dataGridView1.Size = new System.Drawing.Size(720, 280);
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.panelCRUD.Controls.Add(this.txtNome);
            this.panelCRUD.Controls.Add(this.lblNome);
            this.panelCRUD.Controls.Add(this.btnAggiungi);
            this.panelCRUD.Controls.Add(this.btnModifica);
            this.panelCRUD.Controls.Add(this.btnElimina);
            this.panelCRUD.Controls.Add(this.dataGridView1);

            // ---------------------------------------------------------
            // PANEL SENSORI
            // ---------------------------------------------------------
            this.panelSensori.Location = new System.Drawing.Point(20, 70);
            this.panelSensori.Size = new System.Drawing.Size(760, 400);
            this.panelSensori.Visible = false;

            this.comboFiltroSensore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroSensore.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.comboFiltroSensore.Location = new System.Drawing.Point(20, 10);
            this.comboFiltroSensore.Size = new System.Drawing.Size(200, 30);

            this.btnAggiorna.Text = "Aggiorna";
            this.btnAggiorna.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAggiorna.Location = new System.Drawing.Point(240, 10);
            this.btnAggiorna.Size = new System.Drawing.Size(120, 30);

            this.dgvDatiSensore.Location = new System.Drawing.Point(20, 60);
            this.dgvDatiSensore.Size = new System.Drawing.Size(350, 320);
            this.dgvDatiSensore.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.chartSensore.Location = new System.Drawing.Point(390, 10);
            this.chartSensore.Size = new System.Drawing.Size(350, 370);

            var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1");
            this.chartSensore.ChartAreas.Add(area);

            this.panelSensori.Controls.Add(this.comboFiltroSensore);
            this.panelSensori.Controls.Add(this.btnAggiorna);
            this.panelSensori.Controls.Add(this.dgvDatiSensore);
            this.panelSensori.Controls.Add(this.chartSensore);

            // ---------------------------------------------------------
            // PANEL STORICO
            // ---------------------------------------------------------
            this.panelStorico.Location = new System.Drawing.Point(20, 70);
            this.panelStorico.Size = new System.Drawing.Size(760, 400);
            this.panelStorico.Visible = false;

            this.dgvStorico.Location = new System.Drawing.Point(20, 20);
            this.dgvStorico.Size = new System.Drawing.Size(720, 350);
            this.dgvStorico.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.panelStorico.Controls.Add(this.dgvStorico);

            // ---------------------------------------------------------
            // PANEL MANUTENZIONE
            // ---------------------------------------------------------
            this.panelManutenzione.Location = new System.Drawing.Point(20, 70);
            this.panelManutenzione.Size = new System.Drawing.Size(760, 400);
            this.panelManutenzione.Visible = false;

            this.dgvManutenzione.Location = new System.Drawing.Point(20, 20);
            this.dgvManutenzione.Size = new System.Drawing.Size(720, 350);
            this.dgvManutenzione.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.panelManutenzione.Controls.Add(this.dgvManutenzione);

            // ---------------------------------------------------------
            // FORM
            // ---------------------------------------------------------
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.comboSezione);
            this.Controls.Add(this.panelCRUD);
            this.Controls.Add(this.panelSensori);
            this.Controls.Add(this.panelStorico);
            this.Controls.Add(this.panelManutenzione);

            this.Text = "Gestionale Nasone";
        }

        #endregion

        private System.Windows.Forms.ComboBox comboSezione;

        private System.Windows.Forms.Panel panelCRUD;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Button btnAggiungi;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnElimina;
        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.Panel panelSensori;
        private System.Windows.Forms.ComboBox comboFiltroSensore;
        private System.Windows.Forms.Button btnAggiorna;
        private System.Windows.Forms.DataGridView dgvDatiSensore;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSensore;

        private System.Windows.Forms.Panel panelStorico;
        private System.Windows.Forms.DataGridView dgvStorico;

        private System.Windows.Forms.Panel panelManutenzione;
        private System.Windows.Forms.DataGridView dgvManutenzione;

        private System.Windows.Forms.Timer timerRefresh;   // <-- CORRETTO
    }
}
