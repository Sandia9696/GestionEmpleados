namespace GestionEmpleados
{
    partial class MainForm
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
            Button btnEmp;
            Button btnQuickSearch;
            Button btnListEmp;
            Button btnUploadData;
            Button btnMgmntLookups;
            Button btnExams;
            Button btnCourses;
            Button btnFiles;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelSideMenu = new Panel();
            panelSubMenuLookups = new Panel();
            panelSubMenuEmp = new Panel();
            panelLogo = new Panel();
            pcLogo = new PictureBox();
            divisor = new Label();
            panelApp = new Panel();
            btnEmp = new Button();
            btnQuickSearch = new Button();
            btnListEmp = new Button();
            btnUploadData = new Button();
            btnMgmntLookups = new Button();
            btnExams = new Button();
            btnCourses = new Button();
            btnFiles = new Button();
            panelSideMenu.SuspendLayout();
            panelSubMenuLookups.SuspendLayout();
            panelSubMenuEmp.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcLogo).BeginInit();
            SuspendLayout();
            // 
            // btnEmp
            // 
            btnEmp.BackColor = Color.LightSlateGray;
            btnEmp.BackgroundImageLayout = ImageLayout.None;
            btnEmp.Dock = DockStyle.Top;
            btnEmp.FlatAppearance.BorderSize = 0;
            btnEmp.FlatStyle = FlatStyle.Flat;
            btnEmp.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmp.ForeColor = Color.MintCream;
            btnEmp.Location = new Point(0, 118);
            btnEmp.Name = "btnEmp";
            btnEmp.Padding = new Padding(10, 0, 0, 0);
            btnEmp.Size = new Size(247, 60);
            btnEmp.TabIndex = 9;
            btnEmp.Text = "Empleados";
            btnEmp.TextAlign = ContentAlignment.MiddleLeft;
            btnEmp.UseVisualStyleBackColor = false;
            btnEmp.Click += btnListEmp_Click;
            // 
            // btnQuickSearch
            // 
            btnQuickSearch.BackColor = Color.Transparent;
            btnQuickSearch.BackgroundImageLayout = ImageLayout.None;
            btnQuickSearch.Dock = DockStyle.Top;
            btnQuickSearch.FlatAppearance.BorderSize = 0;
            btnQuickSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnQuickSearch.FlatStyle = FlatStyle.Flat;
            btnQuickSearch.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuickSearch.ForeColor = Color.White;
            btnQuickSearch.Location = new Point(0, 0);
            btnQuickSearch.Name = "btnQuickSearch";
            btnQuickSearch.Padding = new Padding(35, 0, 0, 0);
            btnQuickSearch.Size = new Size(247, 60);
            btnQuickSearch.TabIndex = 11;
            btnQuickSearch.Text = "Busqueda Rápida";
            btnQuickSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnQuickSearch.UseVisualStyleBackColor = false;
            btnQuickSearch.Click += btnQuickSearch_Click;
            // 
            // btnListEmp
            // 
            btnListEmp.BackColor = Color.Transparent;
            btnListEmp.BackgroundImageLayout = ImageLayout.None;
            btnListEmp.Dock = DockStyle.Top;
            btnListEmp.FlatAppearance.BorderSize = 0;
            btnListEmp.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnListEmp.FlatStyle = FlatStyle.Flat;
            btnListEmp.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnListEmp.ForeColor = Color.White;
            btnListEmp.Location = new Point(0, 60);
            btnListEmp.Name = "btnListEmp";
            btnListEmp.Padding = new Padding(35, 0, 0, 0);
            btnListEmp.Size = new Size(247, 60);
            btnListEmp.TabIndex = 12;
            btnListEmp.Text = "Lista Empleados";
            btnListEmp.TextAlign = ContentAlignment.MiddleLeft;
            btnListEmp.UseVisualStyleBackColor = false;
            btnListEmp.Click += btnListEmp_Click_1;
            // 
            // btnUploadData
            // 
            btnUploadData.BackColor = Color.Transparent;
            btnUploadData.BackgroundImageLayout = ImageLayout.None;
            btnUploadData.Dock = DockStyle.Top;
            btnUploadData.FlatAppearance.BorderSize = 0;
            btnUploadData.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnUploadData.FlatStyle = FlatStyle.Flat;
            btnUploadData.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUploadData.ForeColor = Color.White;
            btnUploadData.Location = new Point(0, 120);
            btnUploadData.Name = "btnUploadData";
            btnUploadData.Padding = new Padding(35, 0, 0, 0);
            btnUploadData.Size = new Size(247, 60);
            btnUploadData.TabIndex = 13;
            btnUploadData.Text = "Cargar Datos";
            btnUploadData.TextAlign = ContentAlignment.MiddleLeft;
            btnUploadData.UseVisualStyleBackColor = false;
            btnUploadData.Click += btnUploadData_Click;
            // 
            // btnMgmntLookups
            // 
            btnMgmntLookups.BackColor = Color.LightSlateGray;
            btnMgmntLookups.BackgroundImageLayout = ImageLayout.None;
            btnMgmntLookups.Dock = DockStyle.Top;
            btnMgmntLookups.FlatAppearance.BorderSize = 0;
            btnMgmntLookups.FlatStyle = FlatStyle.Flat;
            btnMgmntLookups.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMgmntLookups.ForeColor = Color.MintCream;
            btnMgmntLookups.Location = new Point(0, 358);
            btnMgmntLookups.Name = "btnMgmntLookups";
            btnMgmntLookups.Padding = new Padding(10, 0, 0, 0);
            btnMgmntLookups.Size = new Size(247, 60);
            btnMgmntLookups.TabIndex = 18;
            btnMgmntLookups.Text = "Gestión Catalogos";
            btnMgmntLookups.TextAlign = ContentAlignment.MiddleLeft;
            btnMgmntLookups.UseVisualStyleBackColor = false;
            btnMgmntLookups.Click += btnMgmntLookups_Click_1;
            // 
            // btnExams
            // 
            btnExams.BackColor = Color.Transparent;
            btnExams.BackgroundImageLayout = ImageLayout.None;
            btnExams.Dock = DockStyle.Top;
            btnExams.FlatAppearance.BorderSize = 0;
            btnExams.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnExams.FlatStyle = FlatStyle.Flat;
            btnExams.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExams.ForeColor = Color.White;
            btnExams.Location = new Point(0, 120);
            btnExams.Name = "btnExams";
            btnExams.Padding = new Padding(35, 0, 0, 0);
            btnExams.Size = new Size(247, 60);
            btnExams.TabIndex = 16;
            btnExams.Text = "Examenes";
            btnExams.TextAlign = ContentAlignment.MiddleLeft;
            btnExams.UseVisualStyleBackColor = false;
            btnExams.Click += btnExams_Click;
            // 
            // btnCourses
            // 
            btnCourses.BackColor = Color.Transparent;
            btnCourses.BackgroundImageLayout = ImageLayout.None;
            btnCourses.Dock = DockStyle.Top;
            btnCourses.FlatAppearance.BorderSize = 0;
            btnCourses.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCourses.ForeColor = Color.White;
            btnCourses.Location = new Point(0, 60);
            btnCourses.Name = "btnCourses";
            btnCourses.Padding = new Padding(35, 0, 0, 0);
            btnCourses.Size = new Size(247, 60);
            btnCourses.TabIndex = 15;
            btnCourses.Text = "Cursos";
            btnCourses.TextAlign = ContentAlignment.MiddleLeft;
            btnCourses.UseVisualStyleBackColor = false;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnFiles
            // 
            btnFiles.BackColor = Color.Transparent;
            btnFiles.BackgroundImageLayout = ImageLayout.None;
            btnFiles.Dock = DockStyle.Top;
            btnFiles.FlatAppearance.BorderSize = 0;
            btnFiles.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 86, 104);
            btnFiles.FlatStyle = FlatStyle.Flat;
            btnFiles.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFiles.ForeColor = Color.White;
            btnFiles.Location = new Point(0, 0);
            btnFiles.Name = "btnFiles";
            btnFiles.Padding = new Padding(35, 0, 0, 0);
            btnFiles.Size = new Size(247, 60);
            btnFiles.TabIndex = 14;
            btnFiles.Text = "Documentos";
            btnFiles.TextAlign = ContentAlignment.MiddleLeft;
            btnFiles.UseVisualStyleBackColor = false;
            btnFiles.Click += btnFiles_Click;
            // 
            // panelSideMenu
            // 
            panelSideMenu.AutoScroll = true;
            panelSideMenu.BackColor = Color.FromArgb(1, 35, 56);
            panelSideMenu.Controls.Add(panelSubMenuLookups);
            panelSideMenu.Controls.Add(btnMgmntLookups);
            panelSideMenu.Controls.Add(panelSubMenuEmp);
            panelSideMenu.Controls.Add(btnEmp);
            panelSideMenu.Controls.Add(panelLogo);
            panelSideMenu.Dock = DockStyle.Left;
            panelSideMenu.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panelSideMenu.Location = new Point(0, 0);
            panelSideMenu.Name = "panelSideMenu";
            panelSideMenu.Size = new Size(247, 961);
            panelSideMenu.TabIndex = 7;
            // 
            // panelSubMenuLookups
            // 
            panelSubMenuLookups.Controls.Add(btnExams);
            panelSubMenuLookups.Controls.Add(btnCourses);
            panelSubMenuLookups.Controls.Add(btnFiles);
            panelSubMenuLookups.Dock = DockStyle.Top;
            panelSubMenuLookups.Location = new Point(0, 418);
            panelSubMenuLookups.Name = "panelSubMenuLookups";
            panelSubMenuLookups.Size = new Size(247, 180);
            panelSubMenuLookups.TabIndex = 19;
            // 
            // panelSubMenuEmp
            // 
            panelSubMenuEmp.Controls.Add(btnUploadData);
            panelSubMenuEmp.Controls.Add(btnListEmp);
            panelSubMenuEmp.Controls.Add(btnQuickSearch);
            panelSubMenuEmp.Dock = DockStyle.Top;
            panelSubMenuEmp.Location = new Point(0, 178);
            panelSubMenuEmp.Name = "panelSubMenuEmp";
            panelSubMenuEmp.Size = new Size(247, 180);
            panelSubMenuEmp.TabIndex = 16;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(pcLogo);
            panelLogo.Controls.Add(divisor);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(247, 118);
            panelLogo.TabIndex = 0;
            // 
            // pcLogo
            // 
            pcLogo.Image = (Image)resources.GetObject("pcLogo.Image");
            pcLogo.Location = new Point(0, 5);
            pcLogo.Name = "pcLogo";
            pcLogo.Size = new Size(247, 96);
            pcLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pcLogo.TabIndex = 0;
            pcLogo.TabStop = false;
            // 
            // divisor
            // 
            divisor.AutoSize = true;
            divisor.BackColor = Color.Transparent;
            divisor.Font = new Font("Showcard Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            divisor.ForeColor = SystemColors.ControlLightLight;
            divisor.Location = new Point(2, 86);
            divisor.Name = "divisor";
            divisor.Size = new Size(241, 23);
            divisor.TabIndex = 1;
            divisor.Text = "_____________________";
            // 
            // panelApp
            // 
            panelApp.BackColor = Color.White;
            panelApp.Dock = DockStyle.Fill;
            panelApp.Location = new Point(247, 0);
            panelApp.Name = "panelApp";
            panelApp.Size = new Size(1437, 961);
            panelApp.TabIndex = 8;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MintCream;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1684, 961);
            Controls.Add(panelApp);
            Controls.Add(panelSideMenu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Gestion Empleados AICM";
            Load += MainForm_Load;
            panelSideMenu.ResumeLayout(false);
            panelSubMenuLookups.ResumeLayout(false);
            panelSubMenuEmp.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelSideMenu;
        private Panel panelLogo;
        private PictureBox pcLogo;
        private Label divisor;
        private Panel panelSubMenuEmp;
        private Panel panelSubMenuLookups;
        private Panel panelApp;
    }
}
