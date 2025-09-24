using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;

namespace GestionEmpleados.Data
{
    public class EmpleadoRepo
    {
        private readonly string _cs = Db.ConnStr;

        public List<Empleado> BuscarPorNombre(string texto)
        {
            var lista = new List<Empleado>();

            using var c = new SqliteConnection(_cs);
            c.Open();

            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Clave, Nombre, ApellidoPaterno, ApellidoMaterno, Cargo, Turno, Terminal,
                       FechaAlta, FechaIngreso, Activo
                FROM Empleados
                WHERE (Nombre || ' ' || ApellidoPaterno || ' ' || IFNULL(ApellidoMaterno, ''))
                      LIKE '%' || $t || '%'
                ORDER BY ApellidoPaterno, Nombre
                LIMIT 200;";

            cmd.Parameters.AddWithValue("$t", texto);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Empleado
                {
                    Id = r.GetInt32(0),
                    Clave = r.IsDBNull(1) ? null : r.GetString(1),
                    Nombre = r.GetString(2),
                    ApellidoPaterno = r.GetString(3),
                    ApellidoMaterno = r.IsDBNull(4) ? null : r.GetString(4),
                    Cargo = r.IsDBNull(5) ? null : r.GetString(5),
                    Turno = r.IsDBNull(6) ? null : r.GetString(6),
                    Terminal = r.IsDBNull(7) ? null : r.GetString(7),
                    FechaAlta = r.IsDBNull(8) ? null : DateTime.Parse(r.GetString(8)),
                    FechaIngreso = r.IsDBNull(9) ? null : DateTime.Parse(r.GetString(9)),
                    Activo = r.GetInt32(10) == 1
                });
            }

            return lista;
        }

        public Empleado? GetById(int id)
        {
            using var c = new SqliteConnection(_cs);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                SELECT Id, Clave, Nombre, ApellidoPaterno, ApellidoMaterno, Cargo, Turno, Terminal,
                                       FechaAlta, FechaIngreso, Activo
                                FROM Empleados WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new Empleado
            {
                Id = r.GetInt32(0),
                Clave = r.IsDBNull(1) ? null : r.GetString(1),
                Nombre = r.GetString(2),
                ApellidoPaterno = r.GetString(3),
                ApellidoMaterno = r.IsDBNull(4) ? null : r.GetString(4),
                Cargo = r.IsDBNull(5) ? null : r.GetString(5),
                Turno = r.IsDBNull(6) ? null : r.GetString(6),
                Terminal = r.IsDBNull(7) ? null : r.GetString(7),
                FechaAlta = r.IsDBNull(8) ? null : DateTime.Parse(r.GetString(8)),
                FechaIngreso = r.IsDBNull(9) ? null : DateTime.Parse(r.GetString(9)),
                Activo = r.GetInt32(10) == 1
            };
        }

        public void ActualizarDatosGenerales(Empleado e)
        {
            using var c = new SqliteConnection(Db.ConnStr);
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                                UPDATE Empleados SET
                                    Cargo=$Cargo, Turno=$Turno, Terminal=$Terminal,
                                    FechaAlta=$FA, FechaIngreso=$FI, Activo=$Act
                                WHERE Id=$Id;";
            cmd.Parameters.AddWithValue("$Cargo", (object?)e.Cargo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$Turno", (object?)e.Turno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$Terminal", (object?)e.Terminal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$FA", (object?)e.FechaAlta?.ToString("yyyy-MM-dd") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$FI", (object?)e.FechaIngreso?.ToString("yyyy-MM-dd") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$Act", e.Activo ? 1 : 0);
            cmd.Parameters.AddWithValue("$Id", e.Id);
            cmd.ExecuteNonQuery();
        }
    }
}
