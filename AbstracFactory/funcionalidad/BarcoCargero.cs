using AbstracMethod.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.funcionalidad
{
    public class BarcoCargero : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("Carga completa y autorizado a moverse ");
        }

        public void frenar()
        {
            Console.WriteLine("Cargero enviado a disminuir los nudos del cargero");
        }

        public void Moverse()
        {
            Console.WriteLine("Se mive a 250 nudos por hora");
        }
    }
}
