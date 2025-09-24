using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpleados.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string? Clave { get; set; }
        public string Nombre { get; set; } = "";
        public string ApellidoPaterno { get; set; } = "";
        public string? ApellidoMaterno { get; set; }
        public string? Cargo { get; set; }
        public string? Turno { get; set; }
        public string? Terminal { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public bool Activo { get; set; }
    }
}
