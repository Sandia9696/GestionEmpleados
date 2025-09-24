using GestionEmpleados.Data;
using GestionEmpleados.Models;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using static GestionEmpleados.Utils.Helpers;
using static System.Windows.Forms.DataFormats;

namespace GestionEmpleados.Forms
{
    public partial class EmpleadoDetalleForm : Form
    {
        private readonly int _empleadoId;
        private readonly EmpleadoRepo _repo = new EmpleadoRepo();
        private readonly DocumentoRepo _docRepo = new DocumentoRepo();
        private readonly CursoRepo _cursoRepo = new CursoRepo();
        private readonly ExamenRepo _examenRepo = new ExamenRepo();
        private readonly EstatusHistRepo _historyRepo = new EstatusHistRepo();
        private const string DateFmt = "dd/MM/yyyy";
        private static readonly CultureInfo EsMx = new CultureInfo("es-MX");
        private BindingList<EmpleadoDocumento> _docs = new();



        public EmpleadoDetalleForm(int empleadoId)
        {
            InitializeComponent();
            gridDocs.AutoGenerateColumns = false;
            _empleadoId = empleadoId;
            this.Load += EmpleadoDetalleForm_Load;
        }

        #region LOAD

        private void EmpleadoDetalleForm_Load(object? sender, EventArgs e)
        {
            var emp = _repo.GetById(_empleadoId);
            if (emp == null)
            {
                MessageBox.Show("No se encontró el empleado.");
                Close();
                return;
            }
            this.Text = $"Expediente: {emp.Nombre} {emp.ApellidoPaterno} {emp.ApellidoMaterno}";
            lblName.Text = $"{emp.Nombre} {emp.ApellidoPaterno} {emp.ApellidoMaterno}";
            lblNoEmpleado.Text = emp.Clave;
            txtCargo.Text = emp.Cargo;
            txtTerminal.Text = emp.Terminal;
            txtTurno.Text = emp.Turno;
            txtFechaAlta.Text = emp.FechaAlta?.ToString(DateFmt);
            txtFechaIng.Text = emp.FechaIngreso?.ToString(DateFmt);
            chkActivo.Checked = emp.Activo;
            chkActivo.Text = emp.Activo ? "Activo" : "Inactivo";

            CargarDocumentos();
            CargarCursos();
            CargarExamenes();
            CargarHistorico();

        }

        private void CargarDocumentos()
        {
            var docs = _docRepo.ListarPorEmpleado(_empleadoId);
            gridDocs.DataSource = docs;
            bsDocs.DataSource = docs;
        }

        private void CargarCursos()
        {
            var curso = _cursoRepo.ListarPorEmpleado(_empleadoId);
            gridCursos.DataSource = curso;
        }

        private void CargarExamenes()
        {
            var exam = _examenRepo.ListarPorEmpleado(_empleadoId);
            gridExamen.DataSource = exam;
        }

        private void CargarHistorico()
        {
            var hist = _historyRepo.ListarPorEmpleado(_empleadoId);
            gridHistorial.DataSource = hist;
        }


        #endregion

        #region UPDATE
        private Empleado _empleadoActual;          // lo que está en BD
        private Empleado _bufferEdicion;           // copia temporal mientras editas
        private bool _editMode = false;
        private readonly ErrorProvider _error = new ErrorProvider();
        private readonly EmpleadoRepo _empleadoRepo = new EmpleadoRepo();


        private void SetEditMode(bool enabled)
        {
            _editMode = enabled;

            // Habilitar / deshabilitar campos
            txtCargo.ReadOnly = !enabled;
            txtTurno.ReadOnly = !enabled;
            txtTerminal.ReadOnly = !enabled;
            txtFechaAlta.ReadOnly = !enabled;
            txtFechaIng.ReadOnly = !enabled;
            chkActivo.Enabled = enabled;


            // Botones
            btnEditar.Enabled = !enabled;
            btnGuardar.Visible = enabled;
            btnCancelar.Visible = enabled;
            btnGuardar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
        }

        #endregion

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region UPDATE

        private void btnEditar_Click(object sender, EventArgs e)
        {
            _empleadoActual = _repo.GetById(_empleadoId);
            // Crea un buffer (copia) para no tocar el objeto original hasta guardar
            _bufferEdicion = new Empleado
            {
                Id = _empleadoActual.Id,
                Clave = _empleadoActual.Clave,
                Nombre = _empleadoActual.Nombre,
                ApellidoPaterno = _empleadoActual.ApellidoPaterno,
                ApellidoMaterno = _empleadoActual.ApellidoMaterno,
                Cargo = _empleadoActual.Cargo,
                Turno = _empleadoActual.Turno,
                Terminal = _empleadoActual.Terminal,
                FechaAlta = _empleadoActual.FechaAlta,
                FechaIngreso = _empleadoActual.FechaIngreso,
                Activo = _empleadoActual.Activo
            };

            // Pinta el buffer en los controles
            PintarModeloEnControles(_bufferEdicion);
            SetEditMode(true);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Restituye los datos originales
            PintarModeloEnControles(_empleadoActual);
            SetEditMode(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!TryLeerControlesEnModelo(_bufferEdicion))
                return; // hubo errores de validación (marcados con ErrorProvider)

            // Persistir
            _empleadoRepo.ActualizarDatosGenerales(_bufferEdicion);

            // Refrescar objeto actual y UI
            _empleadoActual = _empleadoRepo.GetById(_empleadoActual.Id)!;
            PintarModeloEnControles(_empleadoActual);
            SetEditMode(false);
            ToastService.Show(this, "Datos guardados ✅", ToastType.Success);
        }

        #endregion



        private void PintarModeloEnControles(Empleado e)
        {
            txtCargo.Text = e.Cargo ?? "";
            txtTurno.Text = e.Turno ?? "";
            txtTerminal.Text = e.Terminal ?? "";
            txtFechaAlta.Text = e.FechaAlta.HasValue ? e.FechaAlta.Value.ToString(DateFmt, EsMx) : "";
            txtFechaIng.Text = e.FechaIngreso.HasValue ? e.FechaIngreso.Value.ToString(DateFmt, EsMx) : "";
            chkActivo.Checked = e.Activo;
        }

        private bool TryLeerControlesEnModelo(Empleado e)
        {
            _error.Clear();
            bool ok = true;

            e.Cargo = string.IsNullOrWhiteSpace(txtCargo.Text) ? null : txtCargo.Text.Trim();
            e.Turno = string.IsNullOrWhiteSpace(txtTurno.Text) ? null : txtTurno.Text.Trim();
            e.Terminal = string.IsNullOrWhiteSpace(txtTerminal.Text) ? null : txtTerminal.Text.Trim();

            if (!TryParseFechaNullable(txtFechaAlta.Text, out var fa, out var errAlta))
            {
                _error.SetError(txtFechaAlta, errAlta);
                ok = false;
            }
            if (!TryParseFechaNullable(txtFechaIng.Text, out var fi, out var errIng))
            {
                _error.SetError(txtFechaIng, errIng);
                ok = false;
            }
            e.FechaAlta = fa;
            e.FechaIngreso = fi;
            e.Activo = chkActivo.Checked;

            if (fa.HasValue && fi.HasValue && fi.Value < fa.Value)
            {
                _error.SetError(txtFechaIng, "No puede ser anterior a Fecha de Alta");
                ok = false;
            }

            return ok;
        }

        private static bool TryParseFechaNullable(string texto, out DateTime? fecha, out string error)
        {
            fecha = null;
            error = "";

            var t = texto?.Trim();
            if (string.IsNullOrEmpty(t))
                return true;

            if (!Regex.IsMatch(t, @"^\d{2}/\d{2}/\d{4}$"))
            {
                error = $"Formato inválido. Usa {DateFmt}";
                return false;
            }

            if (DateTime.TryParseExact(t, DateFmt, EsMx, DateTimeStyles.None, out var dt))
            {
                fecha = dt.Date;
                return true;
            }

            error = $"Fecha no válida. Usa {DateFmt}";
            return false;
        }
    }
}
