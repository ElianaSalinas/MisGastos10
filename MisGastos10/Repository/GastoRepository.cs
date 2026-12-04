using System;
using System.Collections.Generic;
using System.Text;


namespace MisGastos10.Repository
{
    public class GastoRepository : IGastoRepository
    {
        private readonly AppDatabase _database;
        
        public GastoRepository(AppDatabase database)
        {
            _database = database;
        }

        public async Task<List<Gasto>> ObtenerTodosAsync()
        {
            var db = await _database.ObtenerConexionAsync();
            return await _database.Gastos.ToListAsync();
        }

        public async Task<Gasto> ObtenerTodosPorIdAsync(int id)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.Table<Gasto>()
                .OrderByDescending(g => g.Id)
                .ToListAsync();
        }

        public async Task<int> AgregarAsync(Gasto gasto)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.FindAsync<Gasto>(gasto.Id);
        }

        public async Task<int> ActualizarAsync(Gasto gasto)
        {
            var db = await _database.ObtenerConexionAsync();
            return await db.Gastos.UpdateAsync(gasto);
            
        }

        public async Task<int> EliminarAsync(int id)
        {
            var db = await _database.ObtenerConexionAsync();
            var gasto = await db.DeleteAsync<Gasto>(id);
      
        }

    }
}
