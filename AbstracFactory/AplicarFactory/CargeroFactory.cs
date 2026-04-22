using AbstracMethod.Factory;
using AbstracMethod.funcionalidad;
using AbstracMethod.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.AplicarFactory
{
    public  class CargeroFactory : TransporteFactory
    {
        public override IVehiculo SelecionarVeiculo()
        {
            return new BarcoCargero();
        }
    }
}
