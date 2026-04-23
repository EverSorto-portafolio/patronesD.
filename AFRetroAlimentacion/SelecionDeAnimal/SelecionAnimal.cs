using AFRetroAlimentacion.Reglas;
using System;
using System.Collections.Generic;
using System.Text;

namespace AFRetroAlimentacion.SelecionDeAnimal
{
    public abstract class SelecionAnimal
    {
        public abstract IAcciones Seleccionar();
        public IAcciones Actividad() {
            IAcciones habilidad = Seleccionar();
            habilidad.Habla();
            habilidad.Comida();
            habilidad.Movimiento();
            return habilidad;
        } 
    }
}
