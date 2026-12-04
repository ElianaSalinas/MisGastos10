using System;
using System.Collections.Generic;
using System.Text;
using MisGastos10.Models;
using SQLite;

namespace MisGastos10.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _conexion;

        public async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
        {
            if (_conexion is not null) return _conexion;  

            var ruta = Path.Combine(FileSystem.AppDataDirectory, "gastos.db3");

            var conexion = new SQLiteAsyncConnection(ruta);
            await conexion.CreateTableAsync<Gasto>();      

            _conexion = conexion;
            return _conexion;
        }
    }
}
