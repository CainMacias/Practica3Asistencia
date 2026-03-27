namespace Practica3Asistencia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            btnImportar = new Button();
            dateTimePicker = new DateTimePicker();
            txtMatricula = new TextBox();
            labelMatricula = new Label();
            dataGridView1 = new DataGridView();
            matricula = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            apPat = new DataGridViewTextBoxColumn();
            apMat = new DataGridViewTextBoxColumn();
            asistio = new DataGridViewCheckBoxColumn();
            ofdExcel = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnImportar);
            splitContainer1.Panel1.Controls.Add(dateTimePicker);
            splitContainer1.Panel1.Controls.Add(txtMatricula);
            this.txtMatricula.TextChanged += new System.EventHandler(this.txtMatricula_TextChanged);
            splitContainer1.Panel1.Controls.Add(labelMatricula);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Panel2.Paint += splitContainer1_Panel2_Paint;
            splitContainer1.Size = new Size(791, 450);
            splitContainer1.SplitterDistance = 135;
            splitContainer1.TabIndex = 0;
            // 
            // btnImportar
            // 
            btnImportar.Location = new Point(585, 30);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(94, 29);
            btnImportar.TabIndex = 4;
            btnImportar.Text = "IMPORTAR";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(267, 55);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(250, 27);
            dateTimePicker.TabIndex = 3;
            dateTimePicker.ValueChanged += dateTimePicker_ValueChanged;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(23, 55);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(173, 27);
            txtMatricula.TabIndex = 1;
            
            // 
            // labelMatricula
            // 
            labelMatricula.AutoSize = true;
            labelMatricula.Location = new Point(23, 19);
            labelMatricula.Name = "labelMatricula";
            labelMatricula.Size = new Size(71, 20);
            labelMatricula.TabIndex = 0;
            labelMatricula.Text = "Matricula";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { matricula, nombre, apPat, apMat, asistio });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(791, 311);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // matricula
            // 
            matricula.DataPropertyName = "matricula";
            matricula.HeaderText = "Matricula";
            matricula.MinimumWidth = 6;
            matricula.Name = "matricula";
            matricula.Width = 125;
            // 
            // nombre
            // 
            nombre.DataPropertyName = "nombre";
            nombre.HeaderText = "Nombre";
            nombre.MinimumWidth = 6;
            nombre.Name = "nombre";
            nombre.Width = 125;
            // 
            // apPat
            // 
            apPat.DataPropertyName = "apPat";
            apPat.HeaderText = "Apellido Paterno";
            apPat.MinimumWidth = 6;
            apPat.Name = "apPat";
            apPat.Width = 125;
            // 
            // apMat
            // 
            apMat.DataPropertyName = "apMat";
            apMat.HeaderText = "Apellido Materno";
            apMat.MinimumWidth = 6;
            apMat.Name = "apMat";
            apMat.Width = 125;
            // 
            // asistio
            // 
            asistio.DataPropertyName = "asistio";
            asistio.HeaderText = "Asistencia";
            asistio.MinimumWidth = 6;
            asistio.Name = "asistio";
            asistio.Resizable = DataGridViewTriState.True;
            asistio.SortMode = DataGridViewColumnSortMode.Automatic;
            asistio.Width = 125;
            // 
            // ofdExcel
            // 
            ofdExcel.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(791, 450);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TextBox txtMatricula;
        private Label labelMatricula;
        private DateTimePicker dateTimePicker;
        private DataGridView dataGridView1;
        private Button btnImportar;
        private OpenFileDialog ofdExcel;
        private DataGridViewTextBoxColumn matricula;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn apPat;
        private DataGridViewTextBoxColumn apMat;
        private DataGridViewCheckBoxColumn asistio;
    }
}
