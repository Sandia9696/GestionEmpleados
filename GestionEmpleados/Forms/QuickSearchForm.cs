using GestionEmpleados.Data;
using GestionEmpleados.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEmpleados.Forms
{
    public partial class QuickSearch_ : Form
    {

        private readonly EmpleadoRepo _repo = new EmpleadoRepo();
        public QuickSearch_()
        {
            InitializeComponent();

            txtBuscar.KeyDown += txtBuscar_KeyDown;
            gridResultados.CellDoubleClick += gridResultados_CellDoubleClick;
            gridResultados.KeyDown += gridResultados_KeyDown;

            gridResultados.AutoGenerateColumns = false;

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var repo = new EmpleadoRepo();
            var empleados = repo.BuscarPorNombre(txtBuscar.Text.Trim());
            gridResultados.DataSource = empleados;
        }
        private void gridResultados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirDetalleSeleccionado();
        }

        private void gridResultados_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AbrirDetalleSeleccionado();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Buscar()
        {
            var texto = txtBuscar.Text.Trim();
            var lista = _repo.BuscarPorNombre(texto);
            gridResultados.DataSource = lista;
        }

        private void LimpiarBusqueda()
        {
            txtBuscar.Clear();
            gridResultados.DataSource = null;
            txtBuscar.Focus();
        }

        private void AbrirDetalleSeleccionado()
        {
            if (gridResultados.CurrentRow?.DataBoundItem is Empleado emp)
            {
                using var f = new EmpleadoDetalleForm(emp.Id);
                f.StartPosition = FormStartPosition.CenterParent;
                f.ShowDialog(this);
            }
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Buscar();
                e.Handled = true;
                e.SuppressKeyPress = true; // evita beep
            }
            else if (e.KeyCode == Keys.Escape)
            {
                LimpiarBusqueda();
                e.Handled = true;
            }
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
