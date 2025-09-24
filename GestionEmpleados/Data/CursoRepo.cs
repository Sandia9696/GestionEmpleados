using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;

namespace GestionEmpleados.Data
{
    public class CursoRepo
    {
        private readonly string _cs = Db.ConnStr;
        private const string DateFmt = "dd/MM/yyyy";

        // ---- Catálogo Cursos ----
        public List<Curso> ListarCatalogo()
        {
            var list = new List<Curso>();
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, VigenciaMeses FROM Cursos ORDER BY Nombre;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Curso
                {
                    Id = r.GetInt32(0),
                    Nombre = r.GetString(1),
                    VigenciaMeses = r.IsDBNull(2) ? 0 : r.GetInt32(2)
                });
            }
            return list;
        }

        public Curso? ObtenerCurso(int cursoId)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, VigenciaMeses FROM Cursos WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", cursoId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Curso
            {
                Id = r.GetInt32(0),
                Nombre = r.GetString(1),
                VigenciaMeses = r.IsDBNull(2) ? 0 : r.GetInt32(2)
            };
        }

        // ---- EmpleadoCursos ----
        public List<EmpleadoCurso> ListarPorEmpleado(int empleadoId)
        {
            var list = new List<EmpleadoCurso>();
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                SELECT ec.Id, ec.EmpleadoId, ec.CursoId, cu.Nombre AS CursoNombre,
                                       ec.FechaToma, ec.FechaVence, ec.Evidencia
                                FROM EmpleadoCursos ec
                                JOIN Cursos cu ON cu.Id = ec.CursoId
                                WHERE ec.EmpleadoId = $emp
                                ORDER BY ec.FechaToma DESC;";
            cmd.Parameters.AddWithValue("$emp", empleadoId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmpleadoCurso
                {
                    Id = r.GetInt32(0),
                    EmpleadoId = r.GetInt32(1),
                    CursoId = r.GetInt32(2),
                    CursoNombre = r.GetString(3),
                    FechaToma = DateTime.Parse(r.GetString(4)),
                    FechaVence = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5)),
                    Evidencia = r.IsDBNull(6) ? null : r.GetString(6)
                });
            }
            return list;
        }

        public int Agregar(EmpleadoCurso ec)
        {
            // Calcular fecha de vencimiento según catálogo
            var curso = ObtenerCurso(ec.CursoId);
            ec.FechaVence = CalcularFechaVence(ec.FechaToma, curso?.VigenciaMeses ?? 0);

            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                INSERT INTO EmpleadoCursos (EmpleadoId, CursoId, FechaToma, FechaVence, Evidencia)
                                VALUES ($emp, $cur, $ft, $fv, $ev);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$emp", ec.EmpleadoId);
            cmd.Parameters.AddWithValue("$cur", ec.CursoId);
            cmd.Parameters.AddWithValue("$ft", ec.FechaToma.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$fv", (object?)ec.FechaVence?.ToString(DateFmt) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$ev", (object?)ec.Evidencia ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Actualizar(EmpleadoCurso ec)
        {
            var curso = ObtenerCurso(ec.CursoId);
            ec.FechaVence = CalcularFechaVence(ec.FechaToma, curso?.VigenciaMeses ?? 0);

            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                UPDATE EmpleadoCursos
                                SET CursoId=$cur, FechaToma=$ft, FechaVence=$fv, Evidencia=$ev
                                WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", ec.Id);
            cmd.Parameters.AddWithValue("$cur", ec.CursoId);
            cmd.Parameters.AddWithValue("$ft", ec.FechaToma.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$fv", (object?)ec.FechaVence?.ToString(DateFmt) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$ev", (object?)ec.Evidencia ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM EmpleadoCursos WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        private static DateTime? CalcularFechaVence(DateTime fechaBase, int vigenciaMeses)
            => vigenciaMeses > 0 ? fechaBase.AddMonths(vigenciaMeses) : (DateTime?)null;
    }
}
