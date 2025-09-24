namespace GestionEmpleados.Forms
{
    partial class EmpleadoDetalleForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmpleadoDetalleForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            empleadoRepoBindingSource = new BindingSource(components);
            panelApp = new TableLayoutPanel();
            panelHead = new Panel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            lblNoEmpleado = new Label();
            lblName = new Label();
            picUser = new PictureBox();
            splitBody = new SplitContainer();
            txtTurno = new TextBox();
            txtTerminal = new TextBox();
            lblTerminal = new Label();
            txtCargo = new TextBox();
            lblCargo = new Label();
            lblTurno = new Label();
            chkActivo = new CheckBox();
            txtFechaAlta = new TextBox();
            lblFechaAlta = new Label();
            txtFechaIng = new TextBox();
            lblFechaIng = new Label();
            lblEstado = new Label();
            panelDetails = new Panel();
            toolStrip1 = new ToolStrip();
            tsbtnAdd = new ToolStripButton();
            tsbtnEdit = new ToolStripButton();
            tsbtnDelete = new ToolStripButton();
            btnClose = new Button();
            tabControlDetails = new TabControl();
            tabDocumentos = new TabPage();
            gridDocs = new DataGridView();
            bsDocs = new BindingSource(components);
            tabCursos = new TabPage();
            gridCursos = new DataGridView();
            CursoNombre = new DataGridViewTextBoxColumn();
            FolioCurso = new DataGridViewTextBoxColumn();
            FechaTomaCurso = new DataGridViewTextBoxColumn();
            FechaVenceCurso = new DataGridViewTextBoxColumn();
            EvidenciaCurso = new DataGridViewTextBoxColumn();
            tabExams = new TabPage();
            gridExamen = new DataGridView();
            ExamenNombre = new DataGridViewTextBoxColumn();
            FechaTomaExamen = new DataGridViewTextBoxColumn();
            FechaVenceExamen = new DataGridViewTextBoxColumn();
            EvidenciaExamen = new DataGridViewTextBoxColumn();
            tabHistory = new TabPage();
            gridHistorial = new DataGridView();
            EstatusHist = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            Fecha = new DataGridViewTextBoxColumn();
            DocumentoNombre = new DataGridViewComboBoxColumn();
            Folio = new DataGridViewTextBoxColumn();
            FechaVence = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Observaciones = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)empleadoRepoBindingSource).BeginInit();
            panelApp.SuspendLayout();
            panelHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitBody).BeginInit();
            splitBody.Panel1.SuspendLayout();
            splitBody.Panel2.SuspendLayout();
            splitBody.SuspendLayout();
            panelDetails.SuspendLayout();
            toolStrip1.SuspendLayout();
            tabControlDetails.SuspendLayout();
            tabDocumentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDocs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsDocs).BeginInit();
            tabCursos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCursos).BeginInit();
            tabExams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridExamen).BeginInit();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHistorial).BeginInit();
            SuspendLayout();
            // 
            // empleadoRepoBindingSource
            // 
            empleadoRepoBindingSource.DataSource = typeof(Data.EmpleadoRepo);
            // 
            // panelApp
            // 
            panelApp.BackColor = Color.AliceBlue;
            panelApp.ColumnCount = 3;
            panelApp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            panelApp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94F));
            panelApp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            panelApp.Controls.Add(panelHead, 1, 1);
            panelApp.Controls.Add(splitBody, 1, 2);
            panelApp.Controls.Add(panelDetails, 1, 3);
            panelApp.Dock = DockStyle.Fill;
            panelApp.Location = new Point(0, 0);
            panelApp.Name = "panelApp";
            panelApp.RowCount = 5;
            panelApp.RowStyles.Add(new RowStyle(SizeType.Percent, 2F));
            panelApp.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));
            panelApp.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            panelApp.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            panelApp.RowStyles.Add(new RowStyle(SizeType.Percent, 2F));
            panelApp.Size = new Size(920, 819);
            panelApp.TabIndex = 11;
            // 
            // panelHead
            // 
            panelHead.BackColor = Color.White;
            panelHead.Controls.Add(btnCancelar);
            panelHead.Controls.Add(btnGuardar);
            panelHead.Controls.Add(btnEditar);
            panelHead.Controls.Add(lblNoEmpleado);
            panelHead.Controls.Add(lblName);
            panelHead.Controls.Add(picUser);
            panelHead.Dock = DockStyle.Fill;
            panelHead.Location = new Point(30, 19);
            panelHead.Name = "panelHead";
            panelHead.Size = new Size(858, 108);
            panelHead.TabIndex = 13;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Right;
            btnCancelar.BackColor = Color.AliceBlue;
            btnCancelar.BackgroundImageLayout = ImageLayout.None;
            btnCancelar.Font = new Font("Calibri", 12F);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(712, 33);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.RightToLeft = RightToLeft.No;
            btnCancelar.Size = new Size(119, 50);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Right;
            btnGuardar.BackColor = Color.AliceBlue;
            btnGuardar.BackgroundImageLayout = ImageLayout.None;
            btnGuardar.Font = new Font("Calibri", 12F);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(574, 33);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.RightToLeft = RightToLeft.No;
            btnGuardar.Size = new Size(119, 50);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Visible = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Right;
            btnEditar.BackColor = Color.AliceBlue;
            btnEditar.BackgroundImageLayout = ImageLayout.None;
            btnEditar.Font = new Font("Calibri", 12F);
            btnEditar.Image = (Image)resources.GetObject("btnEditar.Image");
            btnEditar.Location = new Point(712, 33);
            btnEditar.Name = "btnEditar";
            btnEditar.RightToLeft = RightToLeft.No;
            btnEditar.Size = new Size(119, 50);
            btnEditar.TabIndex = 13;
            btnEditar.Text = "Editar";
            btnEditar.TextAlign = ContentAlignment.MiddleRight;
            btnEditar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // lblNoEmpleado
            // 
            lblNoEmpleado.Anchor = AnchorStyles.Left;
            lblNoEmpleado.AutoSize = true;
            lblNoEmpleado.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoEmpleado.ForeColor = Color.LightSlateGray;
            lblNoEmpleado.Location = new Point(115, 63);
            lblNoEmpleado.Name = "lblNoEmpleado";
            lblNoEmpleado.Size = new Size(157, 23);
            lblNoEmpleado.TabIndex = 12;
            lblNoEmpleado.Text = "Numero Empleado";
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Font = new Font("Calibri", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(54, 86, 104);
            lblName.Location = new Point(112, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(226, 33);
            lblName.TabIndex = 11;
            lblName.Text = "Nombre Empleado";
            // 
            // picUser
            // 
            picUser.Anchor = AnchorStyles.Left;
            picUser.Image = (Image)resources.GetObject("picUser.Image");
            picUser.Location = new Point(30, 28);
            picUser.Name = "picUser";
            picUser.Size = new Size(60, 58);
            picUser.SizeMode = PictureBoxSizeMode.Zoom;
            picUser.TabIndex = 10;
            picUser.TabStop = false;
            // 
            // splitBody
            // 
            splitBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitBody.Location = new Point(37, 140);
            splitBody.Margin = new Padding(10);
            splitBody.Name = "splitBody";
            // 
            // splitBody.Panel1
            // 
            splitBody.Panel1.BackColor = Color.White;
            splitBody.Panel1.Controls.Add(txtTurno);
            splitBody.Panel1.Controls.Add(txtTerminal);
            splitBody.Panel1.Controls.Add(lblTerminal);
            splitBody.Panel1.Controls.Add(txtCargo);
            splitBody.Panel1.Controls.Add(lblCargo);
            splitBody.Panel1.Controls.Add(lblTurno);
            // 
            // splitBody.Panel2
            // 
            splitBody.Panel2.BackColor = Color.White;
            splitBody.Panel2.Controls.Add(chkActivo);
            splitBody.Panel2.Controls.Add(txtFechaAlta);
            splitBody.Panel2.Controls.Add(lblFechaAlta);
            splitBody.Panel2.Controls.Add(txtFechaIng);
            splitBody.Panel2.Controls.Add(lblFechaIng);
            splitBody.Panel2.Controls.Add(lblEstado);
            splitBody.Size = new Size(844, 143);
            splitBody.SplitterDistance = 401;
            splitBody.TabIndex = 17;
            // 
            // txtTurno
            // 
            txtTurno.Anchor = AnchorStyles.Left;
            txtTurno.BackColor = Color.White;
            txtTurno.BorderStyle = BorderStyle.None;
            txtTurno.Font = new Font("Calibri", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTurno.ForeColor = Color.FromArgb(54, 86, 104);
            txtTurno.Location = new Point(205, 108);
            txtTurno.Name = "txtTurno";
            txtTurno.ReadOnly = true;
            txtTurno.Size = new Size(103, 23);
            txtTurno.TabIndex = 21;
            txtTurno.Text = "Terminal";
            // 
            // txtTerminal
            // 
            txtTerminal.Anchor = AnchorStyles.Left;
            txtTerminal.BackColor = Color.White;
            txtTerminal.BorderStyle = BorderStyle.None;
            txtTerminal.Font = new Font("Calibri", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTerminal.ForeColor = Color.FromArgb(54, 86, 104);
            txtTerminal.Location = new Point(26, 108);
            txtTerminal.Name = "txtTerminal";
            txtTerminal.ReadOnly = true;
            txtTerminal.Size = new Size(103, 23);
            txtTerminal.TabIndex = 20;
            txtTerminal.Text = "Terminal";
            // 
            // lblTerminal
            // 
            lblTerminal.Anchor = AnchorStyles.Left;
            lblTerminal.AutoSize = true;
            lblTerminal.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTerminal.ForeColor = Color.LightSlateGray;
            lblTerminal.Location = new Point(23, 82);
            lblTerminal.Name = "lblTerminal";
            lblTerminal.Size = new Size(83, 23);
            lblTerminal.TabIndex = 19;
            lblTerminal.Text = "Terminal:";
            // 
            // txtCargo
            // 
            txtCargo.Anchor = AnchorStyles.Left;
            txtCargo.BackColor = Color.White;
            txtCargo.BorderStyle = BorderStyle.None;
            txtCargo.Font = new Font("Calibri", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCargo.ForeColor = Color.FromArgb(54, 86, 104);
            txtCargo.Location = new Point(26, 37);
            txtCargo.Name = "txtCargo";
            txtCargo.ReadOnly = true;
            txtCargo.Size = new Size(145, 23);
            txtCargo.TabIndex = 18;
            txtCargo.Text = "Cargo Empleado";
            // 
            // lblCargo
            // 
            lblCargo.Anchor = AnchorStyles.Left;
            lblCargo.AutoSize = true;
            lblCargo.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCargo.ForeColor = Color.LightSlateGray;
            lblCargo.Location = new Point(23, 11);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(60, 23);
            lblCargo.TabIndex = 17;
            lblCargo.Text = "Cargo:";
            // 
            // lblTurno
            // 
            lblTurno.Anchor = AnchorStyles.Left;
            lblTurno.AutoSize = true;
            lblTurno.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTurno.ForeColor = Color.LightSlateGray;
            lblTurno.Location = new Point(202, 82);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(60, 23);
            lblTurno.TabIndex = 14;
            lblTurno.Text = "Turno:";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Enabled = false;
            chkActivo.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkActivo.ForeColor = Color.FromArgb(54, 86, 104);
            chkActivo.Location = new Point(30, 107);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(78, 27);
            chkActivo.TabIndex = 33;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtFechaAlta
            // 
            txtFechaAlta.Anchor = AnchorStyles.Left;
            txtFechaAlta.BackColor = Color.White;
            txtFechaAlta.BorderStyle = BorderStyle.None;
            txtFechaAlta.Font = new Font("Calibri", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFechaAlta.ForeColor = Color.FromArgb(54, 86, 104);
            txtFechaAlta.Location = new Point(251, 37);
            txtFechaAlta.Name = "txtFechaAlta";
            txtFechaAlta.ReadOnly = true;
            txtFechaAlta.Size = new Size(112, 23);
            txtFechaAlta.TabIndex = 32;
            txtFechaAlta.Text = "01/01/2025";
            // 
            // lblFechaAlta
            // 
            lblFechaAlta.Anchor = AnchorStyles.Left;
            lblFechaAlta.AutoSize = true;
            lblFechaAlta.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaAlta.ForeColor = Color.LightSlateGray;
            lblFechaAlta.Location = new Point(248, 11);
            lblFechaAlta.Name = "lblFechaAlta";
            lblFechaAlta.Size = new Size(98, 23);
            lblFechaAlta.TabIndex = 31;
            lblFechaAlta.Text = "Fecha Alta:";
            // 
            // txtFechaIng
            // 
            txtFechaIng.Anchor = AnchorStyles.Left;
            txtFechaIng.BackColor = Color.White;
            txtFechaIng.BorderStyle = BorderStyle.None;
            txtFechaIng.Font = new Font("Calibri", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFechaIng.ForeColor = Color.FromArgb(54, 86, 104);
            txtFechaIng.Location = new Point(30, 37);
            txtFechaIng.Name = "txtFechaIng";
            txtFechaIng.ReadOnly = true;
            txtFechaIng.Size = new Size(105, 23);
            txtFechaIng.TabIndex = 30;
            txtFechaIng.Text = "01/01/2025";
            // 
            // lblFechaIng
            // 
            lblFechaIng.Anchor = AnchorStyles.Left;
            lblFechaIng.AutoSize = true;
            lblFechaIng.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaIng.ForeColor = Color.LightSlateGray;
            lblFechaIng.Location = new Point(27, 11);
            lblFechaIng.Name = "lblFechaIng";
            lblFechaIng.Size = new Size(124, 23);
            lblFechaIng.TabIndex = 29;
            lblFechaIng.Text = "Fecha Ingreso:";
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Left;
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Calibri", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.LightSlateGray;
            lblEstado.Location = new Point(27, 82);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(68, 23);
            lblEstado.TabIndex = 27;
            lblEstado.Text = "Estado:";
            // 
            // panelDetails
            // 
            panelDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelDetails.BackColor = Color.White;
            panelDetails.Controls.Add(toolStrip1);
            panelDetails.Controls.Add(btnClose);
            panelDetails.Controls.Add(tabControlDetails);
            panelDetails.Location = new Point(30, 296);
            panelDetails.Name = "panelDetails";
            panelDetails.Size = new Size(858, 501);
            panelDetails.TabIndex = 18;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbtnAdd, tsbtnEdit, tsbtnDelete });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(858, 25);
            toolStrip1.TabIndex = 15;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnAdd
            // 
            tsbtnAdd.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbtnAdd.Image = (Image)resources.GetObject("tsbtnAdd.Image");
            tsbtnAdd.ImageTransparentColor = Color.Magenta;
            tsbtnAdd.Name = "tsbtnAdd";
            tsbtnAdd.Size = new Size(23, 22);
            tsbtnAdd.Text = "Add";
            // 
            // tsbtnEdit
            // 
            tsbtnEdit.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbtnEdit.Image = (Image)resources.GetObject("tsbtnEdit.Image");
            tsbtnEdit.ImageTransparentColor = Color.Magenta;
            tsbtnEdit.Name = "tsbtnEdit";
            tsbtnEdit.Size = new Size(23, 22);
            tsbtnEdit.Text = "toolStripButton2";
            // 
            // tsbtnDelete
            // 
            tsbtnDelete.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbtnDelete.Image = (Image)resources.GetObject("tsbtnDelete.Image");
            tsbtnDelete.ImageTransparentColor = Color.Magenta;
            tsbtnDelete.Name = "tsbtnDelete";
            tsbtnDelete.Size = new Size(23, 22);
            tsbtnDelete.Text = "toolStripButton3";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom;
            btnClose.BackColor = Color.AliceBlue;
            btnClose.BackgroundImageLayout = ImageLayout.None;
            btnClose.Font = new Font("Calibri", 12F);
            btnClose.Location = new Point(365, 458);
            btnClose.Name = "btnClose";
            btnClose.RightToLeft = RightToLeft.No;
            btnClose.Size = new Size(93, 36);
            btnClose.TabIndex = 14;
            btnClose.Text = "Cerrar";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // tabControlDetails
            // 
            tabControlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlDetails.Controls.Add(tabDocumentos);
            tabControlDetails.Controls.Add(tabCursos);
            tabControlDetails.Controls.Add(tabExams);
            tabControlDetails.Controls.Add(tabHistory);
            tabControlDetails.Location = new Point(7, 28);
            tabControlDetails.Name = "tabControlDetails";
            tabControlDetails.SelectedIndex = 0;
            tabControlDetails.Size = new Size(844, 426);
            tabControlDetails.TabIndex = 12;
            // 
            // tabDocumentos
            // 
            tabDocumentos.BackColor = Color.Transparent;
            tabDocumentos.Controls.Add(gridDocs);
            tabDocumentos.Location = new Point(4, 24);
            tabDocumentos.Name = "tabDocumentos";
            tabDocumentos.Padding = new Padding(3);
            tabDocumentos.Size = new Size(836, 398);
            tabDocumentos.TabIndex = 0;
            tabDocumentos.Text = "Documentos";
            // 
            // gridDocs
            // 
            gridDocs.AllowUserToAddRows = false;
            gridDocs.AllowUserToResizeRows = false;
            gridDocs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridDocs.AutoGenerateColumns = false;
            gridDocs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDocs.BackgroundColor = Color.AliceBlue;
            gridDocs.BorderStyle = BorderStyle.None;
            gridDocs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle1.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridDocs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridDocs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDocs.Columns.AddRange(new DataGridViewColumn[] { DocumentoNombre, Folio, FechaVence, Estado, Observaciones });
            gridDocs.DataSource = bsDocs;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 62, 83);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridDocs.DefaultCellStyle = dataGridViewCellStyle2;
            gridDocs.EditMode = DataGridViewEditMode.EditOnF2;
            gridDocs.EnableHeadersVisualStyles = false;
            gridDocs.GridColor = Color.SteelBlue;
            gridDocs.Location = new Point(3, 3);
            gridDocs.Name = "gridDocs";
            gridDocs.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridDocs.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.ControlText;
            gridDocs.RowsDefaultCellStyle = dataGridViewCellStyle4;
            gridDocs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDocs.Size = new Size(830, 392);
            gridDocs.TabIndex = 0;
            // 
            // tabCursos
            // 
            tabCursos.Controls.Add(gridCursos);
            tabCursos.Location = new Point(4, 24);
            tabCursos.Name = "tabCursos";
            tabCursos.Padding = new Padding(3);
            tabCursos.Size = new Size(836, 398);
            tabCursos.TabIndex = 1;
            tabCursos.Text = "Cursos";
            tabCursos.UseVisualStyleBackColor = true;
            // 
            // gridCursos
            // 
            gridCursos.AllowUserToResizeRows = false;
            gridCursos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridCursos.AutoGenerateColumns = false;
            gridCursos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCursos.BackgroundColor = Color.AliceBlue;
            gridCursos.BorderStyle = BorderStyle.None;
            gridCursos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle5.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            gridCursos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            gridCursos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridCursos.Columns.AddRange(new DataGridViewColumn[] { CursoNombre, FolioCurso, FechaTomaCurso, FechaVenceCurso, EvidenciaCurso });
            gridCursos.DataSource = empleadoRepoBindingSource;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle6.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(31, 62, 83);
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            gridCursos.DefaultCellStyle = dataGridViewCellStyle6;
            gridCursos.EditMode = DataGridViewEditMode.EditOnF2;
            gridCursos.EnableHeadersVisualStyles = false;
            gridCursos.GridColor = Color.SteelBlue;
            gridCursos.Location = new Point(3, 3);
            gridCursos.Name = "gridCursos";
            gridCursos.ReadOnly = true;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            gridCursos.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.ControlText;
            gridCursos.RowsDefaultCellStyle = dataGridViewCellStyle8;
            gridCursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCursos.Size = new Size(830, 406);
            gridCursos.TabIndex = 1;
            // 
            // CursoNombre
            // 
            CursoNombre.DataPropertyName = "CursoNombre";
            CursoNombre.HeaderText = "Curso";
            CursoNombre.Name = "CursoNombre";
            CursoNombre.ReadOnly = true;
            // 
            // FolioCurso
            // 
            FolioCurso.DataPropertyName = "Folio";
            FolioCurso.HeaderText = "Folio";
            FolioCurso.Name = "FolioCurso";
            FolioCurso.ReadOnly = true;
            // 
            // FechaTomaCurso
            // 
            FechaTomaCurso.DataPropertyName = "FechaToma";
            FechaTomaCurso.HeaderText = "Fecha Toma";
            FechaTomaCurso.Name = "FechaTomaCurso";
            FechaTomaCurso.ReadOnly = true;
            // 
            // FechaVenceCurso
            // 
            FechaVenceCurso.DataPropertyName = "FechaVence";
            FechaVenceCurso.HeaderText = "Vencimiento";
            FechaVenceCurso.Name = "FechaVenceCurso";
            FechaVenceCurso.ReadOnly = true;
            // 
            // EvidenciaCurso
            // 
            EvidenciaCurso.DataPropertyName = "Evidencia";
            EvidenciaCurso.HeaderText = "Evidencia";
            EvidenciaCurso.Name = "EvidenciaCurso";
            EvidenciaCurso.ReadOnly = true;
            // 
            // tabExams
            // 
            tabExams.Controls.Add(gridExamen);
            tabExams.Location = new Point(4, 24);
            tabExams.Name = "tabExams";
            tabExams.Padding = new Padding(3);
            tabExams.Size = new Size(836, 398);
            tabExams.TabIndex = 2;
            tabExams.Text = "Exámenes";
            tabExams.UseVisualStyleBackColor = true;
            // 
            // gridExamen
            // 
            gridExamen.AllowUserToResizeRows = false;
            gridExamen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridExamen.AutoGenerateColumns = false;
            gridExamen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridExamen.BackgroundColor = Color.AliceBlue;
            gridExamen.BorderStyle = BorderStyle.None;
            gridExamen.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle9.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            gridExamen.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            gridExamen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridExamen.Columns.AddRange(new DataGridViewColumn[] { ExamenNombre, FechaTomaExamen, FechaVenceExamen, EvidenciaExamen });
            gridExamen.DataSource = empleadoRepoBindingSource;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle10.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(31, 62, 83);
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            gridExamen.DefaultCellStyle = dataGridViewCellStyle10;
            gridExamen.EditMode = DataGridViewEditMode.EditOnF2;
            gridExamen.EnableHeadersVisualStyles = false;
            gridExamen.GridColor = Color.SteelBlue;
            gridExamen.Location = new Point(3, 3);
            gridExamen.Name = "gridExamen";
            gridExamen.ReadOnly = true;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = SystemColors.Control;
            dataGridViewCellStyle11.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            gridExamen.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dataGridViewCellStyle12.BackColor = SystemColors.Window;
            dataGridViewCellStyle12.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.ControlText;
            gridExamen.RowsDefaultCellStyle = dataGridViewCellStyle12;
            gridExamen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridExamen.Size = new Size(830, 406);
            gridExamen.TabIndex = 1;
            // 
            // ExamenNombre
            // 
            ExamenNombre.DataPropertyName = "ExamenNombre";
            ExamenNombre.HeaderText = "Examen";
            ExamenNombre.Name = "ExamenNombre";
            ExamenNombre.ReadOnly = true;
            // 
            // FechaTomaExamen
            // 
            FechaTomaExamen.DataPropertyName = "FechaToma";
            FechaTomaExamen.HeaderText = "Fecha Toma";
            FechaTomaExamen.Name = "FechaTomaExamen";
            FechaTomaExamen.ReadOnly = true;
            // 
            // FechaVenceExamen
            // 
            FechaVenceExamen.DataPropertyName = "FechaVence";
            FechaVenceExamen.HeaderText = "Vencimiento";
            FechaVenceExamen.Name = "FechaVenceExamen";
            FechaVenceExamen.ReadOnly = true;
            // 
            // EvidenciaExamen
            // 
            EvidenciaExamen.DataPropertyName = "EvidenciaPath";
            EvidenciaExamen.HeaderText = "Evidencia";
            EvidenciaExamen.Name = "EvidenciaExamen";
            EvidenciaExamen.ReadOnly = true;
            // 
            // tabHistory
            // 
            tabHistory.Controls.Add(gridHistorial);
            tabHistory.Location = new Point(4, 24);
            tabHistory.Name = "tabHistory";
            tabHistory.Padding = new Padding(3);
            tabHistory.Size = new Size(836, 398);
            tabHistory.TabIndex = 3;
            tabHistory.Text = "Historial";
            tabHistory.UseVisualStyleBackColor = true;
            // 
            // gridHistorial
            // 
            gridHistorial.AllowUserToResizeRows = false;
            gridHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridHistorial.AutoGenerateColumns = false;
            gridHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHistorial.BackgroundColor = Color.AliceBlue;
            gridHistorial.BorderStyle = BorderStyle.None;
            gridHistorial.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle13.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dataGridViewCellStyle13.ForeColor = Color.White;
            dataGridViewCellStyle13.SelectionBackColor = Color.FromArgb(92, 153, 197);
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            gridHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            gridHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHistorial.Columns.AddRange(new DataGridViewColumn[] { EstatusHist, dataGridViewTextBoxColumn11, Fecha });
            gridHistorial.DataSource = empleadoRepoBindingSource;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(54, 86, 104);
            dataGridViewCellStyle14.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle14.ForeColor = Color.White;
            dataGridViewCellStyle14.SelectionBackColor = Color.FromArgb(31, 62, 83);
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
            gridHistorial.DefaultCellStyle = dataGridViewCellStyle14;
            gridHistorial.EditMode = DataGridViewEditMode.EditOnF2;
            gridHistorial.EnableHeadersVisualStyles = false;
            gridHistorial.GridColor = Color.SteelBlue;
            gridHistorial.Location = new Point(3, 3);
            gridHistorial.Name = "gridHistorial";
            gridHistorial.ReadOnly = true;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = SystemColors.Control;
            dataGridViewCellStyle15.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle15.ForeColor = Color.White;
            dataGridViewCellStyle15.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle15.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
            gridHistorial.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            dataGridViewCellStyle16.BackColor = SystemColors.Window;
            dataGridViewCellStyle16.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle16.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle16.SelectionBackColor = Color.AliceBlue;
            dataGridViewCellStyle16.SelectionForeColor = SystemColors.ControlText;
            gridHistorial.RowsDefaultCellStyle = dataGridViewCellStyle16;
            gridHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHistorial.Size = new Size(830, 406);
            gridHistorial.TabIndex = 1;
            // 
            // EstatusHist
            // 
            EstatusHist.DataPropertyName = "Estatus";
            EstatusHist.HeaderText = "Accion";
            EstatusHist.Name = "EstatusHist";
            EstatusHist.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.DataPropertyName = "Motivo";
            dataGridViewTextBoxColumn11.HeaderText = "Motivo";
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // Fecha
            // 
            Fecha.DataPropertyName = "Fecha";
            Fecha.HeaderText = "Fecha";
            Fecha.Name = "Fecha";
            Fecha.ReadOnly = true;
            // 
            // DocumentoNombre
            // 
            DocumentoNombre.DataPropertyName = "DocumentoNombre";
            DocumentoNombre.DataSource = bsDocs;
            DocumentoNombre.HeaderText = "Documento";
            DocumentoNombre.Name = "DocumentoNombre";
            DocumentoNombre.ReadOnly = true;
            DocumentoNombre.Resizable = DataGridViewTriState.True;
            DocumentoNombre.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Folio
            // 
            Folio.DataPropertyName = "Folio";
            Folio.HeaderText = "Folio";
            Folio.Name = "Folio";
            Folio.ReadOnly = true;
            // 
            // FechaVence
            // 
            FechaVence.DataPropertyName = "FechaVence";
            FechaVence.HeaderText = "Vencimiento";
            FechaVence.Name = "FechaVence";
            FechaVence.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // Observaciones
            // 
            Observaciones.DataPropertyName = "Observaciones";
            Observaciones.HeaderText = "Observaciones";
            Observaciones.Name = "Observaciones";
            Observaciones.ReadOnly = true;
            // 
            // EmpleadoDetalleForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 819);
            Controls.Add(panelApp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "EmpleadoDetalleForm";
            Text = "EmpleadoDetalleForm";
            ((System.ComponentModel.ISupportInitialize)empleadoRepoBindingSource).EndInit();
            panelApp.ResumeLayout(false);
            panelHead.ResumeLayout(false);
            panelHead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            splitBody.Panel1.ResumeLayout(false);
            splitBody.Panel1.PerformLayout();
            splitBody.Panel2.ResumeLayout(false);
            splitBody.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitBody).EndInit();
            splitBody.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            tabControlDetails.ResumeLayout(false);
            tabDocumentos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDocs).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsDocs).EndInit();
            tabCursos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridCursos).EndInit();
            tabExams.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridExamen).EndInit();
            tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private BindingSource empleadoRepoBindingSource;
        private TableLayoutPanel panelApp;
        private PictureBox picUser;
        private TabControl tabControlDetails;
        private TabPage tabDocumentos;
        private DataGridView gridDocs;
        private TabPage tabCursos;
        private TabPage tabExams;
        private TabPage tabHistory;
        private Panel panelHead;
        private Label lblName;
        private Label lblNoEmpleado;
        private Button btnEditar;
        private SplitContainer splitBody;
        private TextBox txtShift;
        private Label label5;
        private Label lblTurno;
        private Panel panelDetails;
        private TextBox txtCargo;
        private Label lblCargo;
        private Button btnClose;
        private TextBox txtTerminal;
        private Label lblTerminal;
        private TextBox txtFechaAlta;
        private Label lblFechaAlta;
        private TextBox txtFechaIng;
        private Label lblFechaIng;
        private Label lblEstado;
        private TextBox txtPosition;
        private Label label3;
        private TextBox txtStatus;
        private TextBox txtEntryDate;
        private TextBox txtRegisterDate;
        private Label label7;
        private TextBox txtTurno;
        private DataGridView gridCursos;
        private DataGridView gridExamen;
        private DataGridView gridHistorial;
        private DataGridViewTextBoxColumn CursoNombre;
        private DataGridViewTextBoxColumn FolioCurso;
        private DataGridViewTextBoxColumn FechaTomaCurso;
        private DataGridViewTextBoxColumn FechaVenceCurso;
        private DataGridViewTextBoxColumn EvidenciaCurso;
        private DataGridViewTextBoxColumn ExamenNombre;
        private DataGridViewTextBoxColumn FechaTomaExamen;
        private DataGridViewTextBoxColumn FechaVenceExamen;
        private DataGridViewTextBoxColumn EvidenciaExamen;
        private DataGridViewTextBoxColumn EstatusHist;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn Fecha;
        private Button btnGuardar;
        private Button btnCancelar;
        private CheckBox chkActivo;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbtnAdd;
        private ToolStripButton tsbtnEdit;
        private ToolStripButton tsbtnDelete;
        private BindingSource bsDocs;
        private DataGridViewComboBoxColumn DocumentoNombre;
        private DataGridViewTextBoxColumn Folio;
        private DataGridViewTextBoxColumn FechaVence;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn Observaciones;
    }
}