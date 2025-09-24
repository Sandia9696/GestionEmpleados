using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;

namespace GestionEmpleados.Data
{
    public class ExamenRepo
    {
        private readonly string _cs = Db.ConnStr;
        private const string DateFmt = "dd/MM/yyyy";

        // ---- Catálogo Exámenes ----
        public List<Examen> ListarCatalogo()
        {
            var list = new List<Examen>();
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, VigenciaMeses FROM Examenes ORDER BY Nombre;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Examen
                {
                    Id = r.GetInt32(0),
                    Nombre = r.GetString(1),
                    VigenciaMeses = r.IsDBNull(2) ? 0 : r.GetInt32(2)
                });
            }
            return list;
        }

        public Examen? ObtenerExamen(int examenId)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, VigenciaMeses FROM Examenes WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", examenId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Examen
            {
                Id = r.GetInt32(0),
                Nombre = r.GetString(1),
                VigenciaMeses = r.IsDBNull(2) ? 0 : r.GetInt32(2)
            };
        }

        // ---- EmpleadoExamenes ----
        public List<EmpleadoExamen> ListarPorEmpleado(int empleadoId)
        {
            var list = new List<EmpleadoExamen>();
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                SELECT ee.Id, ee.EmpleadoId, ee.ExamenId, ex.Nombre AS ExamenNombre,
                                       ee.FechaToma, ee.FechaVence, ee.EvidenciaPath
                                FROM EmpleadoExamenes ee
                                JOIN Examenes ex ON ex.Id = ee.ExamenId
                                WHERE ee.EmpleadoId = $emp
                                ORDER BY ee.FechaToma DESC;";
            cmd.Parameters.AddWithValue("$emp", empleadoId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmpleadoExamen
                {
                    Id = r.GetInt32(0),
                    EmpleadoId = r.GetInt32(1),
                    ExamenId = r.GetInt32(2),
                    ExamenNombre = r.GetString(3),
                    FechaToma = DateTime.Parse(r.GetString(4)),
                    FechaVence = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5)),
                    EvidenciaPath = r.IsDBNull(6) ? null : r.GetString(6)
                });
            }
            return list;
        }

        public int Agregar(EmpleadoExamen ee)
        {
            var ex = ObtenerExamen(ee.ExamenId);
            ee.FechaVence = CalcularFechaVence(ee.FechaToma, ex?.VigenciaMeses ?? 0);

            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                INSERT INTO EmpleadoExamenes (EmpleadoId, ExamenId, FechaToma, FechaVence, EvidenciaPath)
                                VALUES ($emp, $ex, $ft, $fv, $ev);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$emp", ee.EmpleadoId);
            cmd.Parameters.AddWithValue("$ex", ee.ExamenId);
            cmd.Parameters.AddWithValue("$ft", ee.FechaToma.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$fv", (object?)ee.FechaVence?.ToString(DateFmt) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$ev", (object?)ee.EvidenciaPath ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Actualizar(EmpleadoExamen ee)
        {
            var ex = ObtenerExamen(ee.ExamenId);
            ee.FechaVence = CalcularFechaVence(ee.FechaToma, ex?.VigenciaMeses ?? 0);

            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                UPDATE EmpleadoExamenes
                                SET ExamenId=$ex, FechaToma=$ft, FechaVence=$fv, EvidenciaPath=$ev
                                WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", ee.Id);
            cmd.Parameters.AddWithValue("$ex", ee.ExamenId);
            cmd.Parameters.AddWithValue("$ft", ee.FechaToma.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$fv", (object?)ee.FechaVence?.ToString(DateFmt) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$ev", (object?)ee.EvidenciaPath ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM EmpleadoExamenes WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        private static DateTime? CalcularFechaVence(DateTime fechaBase, int vigenciaMeses)
            => vigenciaMeses > 0 ? fechaBase.AddMonths(vigenciaMeses) : (DateTime?)null;
    }
}
