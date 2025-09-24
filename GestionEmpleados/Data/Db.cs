using Microsoft.Data.Sqlite;
using System.IO;

namespace GestionEmpleados.Data
{
    public static class Db
    {
        public static string FileName = "Empleados.db";

        public static string DataDir = Path.Combine(
         Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
         "GestionEmpleados");

        public static string PathDb
        {
            get
            {
                Directory.CreateDirectory(DataDir);
                return Path.Combine(DataDir, FileName);
            }
        }

        public static string ConnStr => $"Data Source={PathDb}";

        public static void TestConnection()
        {
            using var c = new SqliteConnection(ConnStr);
            c.Open();
        }
    }
}