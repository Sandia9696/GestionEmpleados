using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpleados.Models
{
    public class Examen
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int VigenciaMeses { get; set; }  // 0 = sin vigencia
    }

    public class EmpleadoExamen
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int ExamenId { get; set; }
        public string ExamenNombre { get; set; } = "";  // JOIN con catálogo
        public DateTime FechaToma { get; set; }
        public DateTime? FechaVence { get; set; }
        public string? EvidenciaPath { get; set; }
    }
}
