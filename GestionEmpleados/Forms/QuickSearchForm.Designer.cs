namespace GestionEmpleados.Forms
{
    partial class QuickSearch_
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Button btnClose;
            Button btnSearch;
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickSearch_));
            tableLayoutPanel1 = new TableLayoutPanel();
            gridResultados = new DataGridView();
            Clave = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            ApellidoPaterno = new DataGridViewTextBoxColumn();
            ApellidoMaterno = new DataGridViewTextBoxColumn();
            Cargo = new DataGridViewTextBoxColumn();
            FechaIngreso = new DataGridViewTextBoxColumn();
            Activo = new DataGridViewTextBoxColumn();
            panelApp = new Panel();
            pictureSearch = new PictureBox();
            Title = new Label();
            txtBuscar = new TextBox();
            btnClose = new Button();
            btnSearch = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResultados).BeginInit();
            panelApp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureSearch).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(1, 35, 56);
            btnClose.BackgroundImageLayout = ImageLayout.None;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ControlLightLight;
            btnClose.Location = new Point(1393, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(41, 35);
            btnClose.TabIndex = 7;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click_1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(1, 35, 56);
            btnSearch.BackgroundImageLayout = ImageLayout.None;
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ControlLightLight;
            btnSearch.Location = new Point(24, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(116, 35);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 90F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.Controls.Add(btnClose, 2, 0);
            tableLayoutPanel1.Controls.Add(gridResultados, 1, 2);
            tableLayoutPanel1.Controls.Add(panelApp, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 13F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 77F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.Size = new Size(1437, 961);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // gridResultados
            // 
            gridResultados.AllowUserToResizeRows = false;
            gridResultados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridResultados.BackgroundColor = Color.AliceBlue;
            gridResultados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle1.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridResultados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridResultados.Columns.AddRange(new DataGridViewColumn[] { Clave, Nombre, ApellidoPaterno, ApellidoMaterno, Cargo, FechaIngreso, Activo });
            gridResultados.EnableHeadersVisualStyles = false;
            gridResultados.GridColor = Color.LightSteelBlue;
            gridResultados.Location = new Point(74, 175);
            gridResultados.MultiSelect = false;
            gridResultados.Name = "gridResultados";
            gridResultados.ReadOnly = true;
            gridResultados.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridResultados.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Calibri", 11.25F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.ControlText;
            gridResultados.RowsDefaultCellStyle = dataGridViewCellStyle3;
            gridResultados.ScrollBars = ScrollBars.None;
            gridResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResultados.Size = new Size(1287, 733);
            gridResultados.TabIndex = 3;
            // 
            // Clave
            // 
            Clave.DataPropertyName = "Clave";
            Clave.HeaderText = "No. Empleado";
            Clave.Name = "Clave";
            Clave.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // ApellidoPaterno
            // 
            ApellidoPaterno.DataPropertyName = "ApellidoPaterno";
            ApellidoPaterno.HeaderText = "Apellido Paterno";
            ApellidoPaterno.Name = "ApellidoPaterno";
            ApellidoPaterno.ReadOnly = true;
            // 
            // ApellidoMaterno
            // 
            ApellidoMaterno.DataPropertyName = "ApellidoMaterno";
            ApellidoMaterno.HeaderText = "Apellido Materno";
            ApellidoMaterno.Name = "ApellidoMaterno";
            ApellidoMaterno.ReadOnly = true;
            // 
            // Cargo
            // 
            Cargo.DataPropertyName = "Cargo";
            Cargo.HeaderText = "Cargo";
            Cargo.Name = "Cargo";
            Cargo.ReadOnly = true;
            // 
            // FechaIngreso
            // 
            FechaIngreso.DataPropertyName = "FechaIngreso";
            FechaIngreso.HeaderText = "Fecha Ingreso";
            FechaIngreso.Name = "FechaIngreso";
            FechaIngreso.ReadOnly = true;
            // 
            // Activo
            // 
            Activo.DataPropertyName = "Activo";
            Activo.HeaderText = "Activo";
            Activo.Name = "Activo";
            Activo.ReadOnly = true;
            // 
            // panelApp
            // 
            panelApp.BackColor = Color.White;
            panelApp.Controls.Add(pictureSearch);
            panelApp.Controls.Add(btnSearch);
            panelApp.Controls.Add(Title);
            panelApp.Controls.Add(txtBuscar);
            panelApp.Dock = DockStyle.Fill;
            panelApp.Location = new Point(74, 51);
            panelApp.Name = "panelApp";
            panelApp.RightToLeft = RightToLeft.No;
            panelApp.Size = new Size(1287, 118);
            panelApp.TabIndex = 10;
            // 
            // pictureSearch
            // 
            pictureSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureSearch.Image = (Image)resources.GetObject("pictureSearch.Image");
            pictureSearch.Location = new Point(1244, 25);
            pictureSearch.Name = "pictureSearch";
            pictureSearch.Size = new Size(40, 42);
            pictureSearch.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureSearch.TabIndex = 6;
            pictureSearch.TabStop = false;
            // 
            // Title
            // 
            Title.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Title.AutoSize = true;
            Title.Font = new Font("Calibri", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = Color.FromArgb(54, 86, 104);
            Title.Location = new Point(975, 25);
            Title.Name = "Title";
            Title.Size = new Size(263, 42);
            Title.TabIndex = 3;
            Title.Text = "Busqueda rápida";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.ImeMode = ImeMode.AlphaFull;
            txtBuscar.Location = new Point(158, 41);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(715, 26);
            txtBuscar.TabIndex = 0;
            // 
            // QuickSearch_
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1437, 961);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "QuickSearch_";
            Text = "QuickSearch_";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridResultados).EndInit();
            panelApp.ResumeLayout(false);
            panelApp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureSearch).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView gridResultados;
        private Panel panelApp;
        private PictureBox pictureSearch;
        private Label Title;
        private TextBox txtBuscar;
        private DataGridViewTextBoxColumn Clave;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn ApellidoPaterno;
        private DataGridViewTextBoxColumn ApellidoMaterno;
        private DataGridViewTextBoxColumn Cargo;
        private DataGridViewTextBoxColumn FechaIngreso;
        private DataGridViewTextBoxColumn Activo;
    }
}