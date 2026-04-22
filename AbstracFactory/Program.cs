// tengo que crear el objero que voy a realizar el test 

using AbstracMethod.AplicarFactory;
using AbstracMethod.Factory;
using AbstracMethod.Interfaz;

TransporteFactory transporte;
transporte = new MototaxiFactory();

// ya tengo un objeto con el cual vamos a poder devolver un tipo de transporte 

IVehiculo transporteSelecioando = transporte.SelecionarVeiculo();
          transporte.accionesRealizadasEnElVeiculo();
Console.WriteLine(transporte.GetType());
