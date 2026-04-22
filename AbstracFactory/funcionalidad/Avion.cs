using AbstracMethod.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.funcionalidad
{
    public class Avion : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("Velocidad R1 cumplido");
            Console.WriteLine( "Velocidad @2 de no retorno Cumplido");
        }

        public void frenar()
        {
            Console.WriteLine("Alerones arriba");
        }

        public void Moverse()
        {
            Console.WriteLine("En vuelo ");
        }
    }
}
