using AFRetroAlimentacion.objetosSegirReglas;
using AFRetroAlimentacion.Reglas;
using AFRetroAlimentacion.SelecionDeAnimal;
using System;
using System.Collections.Generic;
using System.Text;

namespace AFRetroAlimentacion.FactoryClass
{
    public class DelfinFactory : SelecionAnimal
    {
        public override IAcciones Seleccionar()
        {
            return new Delfin();
        }
    }
}
