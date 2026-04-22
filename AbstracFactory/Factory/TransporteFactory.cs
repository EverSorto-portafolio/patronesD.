using AbstracMethod.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.Factory
{
    public abstract class TransporteFactory
    {
        public abstract  IVehiculo SelecionarVeiculo();

        public IVehiculo accionesRealizadasEnElVeiculo() {
            IVehiculo veiculoSelecionado = SelecionarVeiculo();
            veiculoSelecionado.arrancar();
            veiculoSelecionado.Moverse();
            veiculoSelecionado.frenar();

            return veiculoSelecionado;
        }

    }
}
