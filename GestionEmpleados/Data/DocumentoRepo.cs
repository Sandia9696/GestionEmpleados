using GestionEmpleados.Models;
using Microsoft.Data.Sqlite;
using Dapper;

namespace GestionEmpleados.Data
{
    public class DocumentoRepo
    {
        private readonly string _cs = Db.ConnStr;

        public List<EmpleadoDocumento> ListarPorEmpleado(int empleadoId)
        {
            var lista = new List<EmpleadoDocumento>();
            using var c = new SqliteConnection(_cs);
            c.Open();

            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                        SELECT ed.Id, ed.EmpleadoId, ed.DocumentoId, dc.Nombre AS DocumentoNombre,
                               ed.Folio, ed.FechaEmite, ed.FechaVence, ed.ArchivoPath, ed.Observaciones, ed.Estado
                        FROM EmpleadoDocumentos ed
                        JOIN Documentos dc ON dc.Id = ed.DocumentoId
                        WHERE ed.EmpleadoId = $emp
                        ORDER BY dc.Nombre;";
            cmd.Parameters.AddWithValue("$emp", empleadoId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new EmpleadoDocumento
                {
                    Id = r.GetInt32(0),
                    EmpleadoId = r.GetInt32(1),
                    DocumentoId = r.GetInt32(2),
                    DocumentoNombre = r.GetString(3),
                    Folio = r.IsDBNull(4) ? null : r.GetString(4),
                    FechaEmite = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5)),
                    FechaVence = r.IsDBNull(6) ? null : DateTime.Parse(r.GetString(6)),
                    ArchivoPath = r.IsDBNull(7) ? null : r.GetString(7),
                    Observaciones = r.IsDBNull(8) ? null : r.GetString(8),
                    Estado = r.IsDBNull(9) ? "Vigente" : r.GetString(9)
                });
            }
            return lista;
        }

        public async Task<int> InsertAsync(EmpleadoDocumento d)
        {
            using var con = new SqliteConnection(_cs);
            var sql = @"INSERT INTO EmpleadoDocumentos
            (EmpleadoId, DocumentoId, Folio, FechaEmite, FechaVence, ArchivoPath, Observaciones, Estado)
            VALUES (@EmpleadoId, @DocumentoId, @Folio, @FechaEmite, @FechaVence, @ArchivoPath, @Observaciones, @Estado);
            SELECT last_insert_rowid();";
            var id = await con.ExecuteScalarAsync<int>(sql, d);
            return id;
        }

        public async Task UpdateAsync(EmpleadoDocumento d)
        {
            using var con = new SqliteConnection(_cs);
            var sql = @"UPDATE EmpleadoDocumentos SET
            DocumentoId=@DocumentoId, Folio=@Folio, FechaEmite=@FechaEmite, FechaVence=@FechaVence,
            ArchivoPath=@ArchivoPath, Observaciones=@Observaciones, Estado=@Estado
            WHERE Id=@Id";
            await con.ExecuteAsync(sql, d);
        }

        public async Task DeleteAsync(int id)
        {
            using var con = new SqliteConnection(_cs);
            await con.ExecuteAsync("DELETE FROM EmpleadoDocumentos WHERE Id=@id", new { id });
        }

        public async Task SaveChangesAsync(IEnumerable<EmpleadoDocumento> items)
        {
            using var con = new SqliteConnection(_cs);
            await con.OpenAsync();
            using var tx = con.BeginTransaction();

            foreach (var it in items)
            {
                switch (it.State)
                {
                    case RowState.Added:
                        var newId = await con.ExecuteScalarAsync<long>(
                            @"INSERT INTO EmpleadoDocumentos
                          (EmpleadoId, DocumentoId, Folio, FechaEmite, FechaVence, ArchivoPath, Observaciones, Estado)
                          VALUES (@EmpleadoId,@DocumentoId,@Folio,@FechaEmite,@FechaVence,@ArchivoPath,@Observaciones,@Estado);
                          SELECT last_insert_rowid();", it, tx);
                        it.Id = (int)newId;
                        it.State = RowState.Unchanged;
                        break;

                    case RowState.Modified:
                        await con.ExecuteAsync(
                            @"UPDATE EmpleadoDocumentos SET
                          DocumentoId=@DocumentoId, Folio=@Folio, FechaEmite=@FechaEmite, FechaVence=@FechaVence,
                          ArchivoPath=@ArchivoPath, Observaciones=@Observaciones, Estado=@Estado
                          WHERE Id=@Id", it, tx);
                        it.State = RowState.Unchanged;
                        break;

                    case RowState.Deleted:
                        await con.ExecuteAsync("DELETE FROM EmpleadoDocumentos WHERE Id=@Id", it, tx);
                        break;
                }
            }

            tx.Commit();
        }
    }
}
