using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MisGastos10.ViewModel
{
    public partial class GastosViewModel : ObservableObject
    {
        public ObservableCollection<Gasto> Gastos { get; } = new ();

        [ObservableProperty] private bool estaCargando;
        [ObservableProperty] private bool tieneError;
        [ObservableProperty] private bool estaVacio;
        [ObservableProperty] private bool tieneDatos;
        [ObservableProperty] private string mensajeError = string.Empty;

        private void EstablecerEstado(bool Cargando, bool Error, bool Vacio, bool Datos, string Mensaje = "")
        {
            estaCargando = Cargando;
            tieneError = Error;
            estaVacio = Vacio;
            tieneDatos = Datos;
            mensajeError = Mensaje;
        }
        [RelayCommand] 
        private async Task CargarAsync()
        {
            EstablecerEstado(true, false, false, false);
            try
            {
                var gastos = await GastoService.ObtenerGastosAsync();
                Gastos.Clear();
                foreach (var gasto in gastos)
                {
                    Gastos.Add(gasto);
                }
                EstablecerEstado(false, false, Gastos.Count == 0, Gastos.Count > 0);
            }
            catch (Exception ex)
            {
                EstablecerEstado(false, true, false, false, ex.Message);
            }
        }

    }

}
