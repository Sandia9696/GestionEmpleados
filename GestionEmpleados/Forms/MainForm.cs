using GestionEmpleados.Data;
using GestionEmpleados.Forms;
using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;

namespace GestionEmpleados
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
            customizeDesing();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                Db.TestConnection();
                using var c = new SqliteConnection(Db.ConnStr);
                c.Open();

                using var countCmd = c.CreateCommand();
                countCmd.CommandText = "SELECT COUNT(*) FROM Empleados;";
                var total = Convert.ToInt32(countCmd.ExecuteScalar());

                MessageBox.Show($"Conexión OK.\nBD: {Db.PathDb}\nEmpleados: {total}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error conectando a la BD:\n" + ex.Message);
            }
        }

        private void customizeDesing()
        {
            panelSubMenuEmp.Visible = false;
            panelSubMenuLookups.Visible = false;
        }

        public void hideSubmenu()
        {
            if (panelSubMenuEmp.Visible) panelSubMenuEmp.Visible = false;
            if (panelSubMenuLookups.Visible) panelSubMenuLookups.Visible = false;
        }

        public void showSubmenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hideSubmenu();
                subMenu.Visible = true;
            }
            else
                subMenu.Visible = false;
        }


        private Form activeForm = null;

        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelApp.Controls.Add(childForm);
            panelApp.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

        }
        private void btnListEmp_Click(object sender, EventArgs e)
        {
            showSubmenu(panelSubMenuEmp);
        }
        private void btnQuickSearch_Click(object sender, EventArgs e)
        {
            openChildForm(new QuickSearch_());
            hideSubmenu();
        }

        private void btnListEmp_Click_1(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnUploadData_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnMgmntLookups_Click_1(object sender, EventArgs e)
        {
            showSubmenu(panelSubMenuLookups);

        }

        private void btnFiles_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnExams_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

    }
}
