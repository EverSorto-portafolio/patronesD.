using AbstracMethod.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.funcionalidad
{
    public class MotoTaxi : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("Desde el parque al desvio"); ;
        }

        public void frenar()
        {
            Console.WriteLine("Freno de tambor con ABS y cola de pato y luces led");
        }

        public void Moverse()
        {
            Console.WriteLine(" Arrancando desde la iglesia");
        }
    }
}
