using AFRetroAlimentacion.FactoryClass;
using AFRetroAlimentacion.Reglas;
using AFRetroAlimentacion.SelecionDeAnimal;

SelecionAnimal selecionar;
selecionar = new DelfinFactory();
IAcciones habilidad = selecionar.Seleccionar();
selecionar.Actividad();