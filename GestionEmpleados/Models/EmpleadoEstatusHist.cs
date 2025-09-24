using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpleados.Models
{
    public class EmpleadoEstatusHist
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string Estatus { get; set; } = "";   // 'Alta' | 'Baja' | 'Reingreso' | 'Cambio'
        public string? Motivo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
