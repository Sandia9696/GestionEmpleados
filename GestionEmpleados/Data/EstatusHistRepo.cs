using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;

namespace GestionEmpleados.Data
{
    public class EstatusHistRepo
    {
        private readonly string _cs = Db.ConnStr;
        private const string DateFmt = "dd/MM/yyyy";

        public List<EmpleadoEstatusHist> ListarPorEmpleado(int empleadoId)
        {
            var list = new List<EmpleadoEstatusHist>();
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                SELECT Id, EmpleadoId, Estatus, Motivo, Fecha
                                FROM EmpleadoEstatusHist
                                WHERE EmpleadoId = $emp
                                ORDER BY date(Fecha) DESC;";
            cmd.Parameters.AddWithValue("$emp", empleadoId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmpleadoEstatusHist
                {
                    Id = r.GetInt32(0),
                    EmpleadoId = r.GetInt32(1),
                    Estatus = r.GetString(2),
                    Motivo = r.IsDBNull(3) ? null : r.GetString(3),
                    Fecha = DateTime.Parse(r.GetString(4))
                });
            }
            return list;
        }

        public int AgregarEntrada(int empleadoId, string estatus, string? motivo, DateTime fecha)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                INSERT INTO EmpleadoEstatusHist (EmpleadoId, Estatus, Motivo, Fecha)
                                VALUES ($e, $est, $mot, $f);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$e", empleadoId);
            cmd.Parameters.AddWithValue("$est", estatus);
            cmd.Parameters.AddWithValue("$mot", (object?)motivo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$f", fecha.ToString(DateFmt));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
