using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpleados.Models
{
    public class Documento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int VigenciaMeses { get;set; }
        public bool Obligatorio { get; set; }

    }

    public class EmpleadoDocumento
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int DocumentoId { get; set; }
        public string DocumentoNombre { get; set; } = ""; // JOIN con catálogo
        public string? Folio { get; set; }
        public DateTime? FechaEmite { get; set; }
        public DateTime? FechaVence { get; set; }
        public string? ArchivoPath { get; set; }
        public string? Observaciones { get; set; }
        public string Estado { get; set; }

        public RowState State { get; set; } = RowState.Unchanged;
    }

    public enum RowState { Unchanged, Added, Modified, Deleted }

    public interface IRowState
    {
        RowState State { get; set; }
    }
}
