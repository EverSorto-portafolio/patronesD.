using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.Factory
{
    public abstract class VehiculoFactory
    {
        public abstract ITransporte MedioDeTransporte();

        // la diferenca entre la parte de las interfaz
        // las interfas no tiene logica 
        // las clases abstracts si la tienen

        public ITransporte selecionar() {
            ITransporte transporte = MedioDeTransporte();
            transporte.start();
            transporte.stop();
            transporte.arrancar();
            return transporte;
        }
    }
}
