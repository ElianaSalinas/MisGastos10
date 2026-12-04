using System;
using System.Collections.Generic;
using System.Text;
using MisGastos10.Models;

namespace MisGastos10.Repository
{
    public interface IGastoRepository
    {
        
         Task<List<Gasto>> ObtenerTodosAsync();
        Task<Gasto?> ObtenerTodosPorIdAsync(int id);
        Task<int> AgregarAsync(Gasto gasto);
        Task<int> ActualizarAsync(Gasto gasto);
        Task<int> EliminarAsync(int id);




    }
}
