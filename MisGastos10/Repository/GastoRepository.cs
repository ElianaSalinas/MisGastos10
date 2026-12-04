using System;
using System.Collections.Generic;
using System.Text;
using MisGastos10.Data;
using MisGastos10.Models;


namespace MisGastos10.Repository
{
    public class GastoRepository : IGastoRepository
    {
        private readonly DatabaseService _database;
        
        public GastoRepository(DatabaseService database)
        {
            _database = database;
        }

        public async Task<List<Gasto>> ObtenerTodosAsync()
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.Table<Gasto>().ToListAsync();
        }

        public async Task<Gasto?> ObtenerTodosPorIdAsync(int id)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.FindAsync<Gasto>(id);
        }

        public async Task<int> AgregarAsync(Gasto gasto)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.InsertAsync(gasto);
        }

        public async Task<int> ActualizarAsync(Gasto gasto)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.UpdateAsync(gasto);
            
        }

        public async Task<int> EliminarAsync(int id)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.DeleteAsync<Gasto>(id);
        }

    }
}
