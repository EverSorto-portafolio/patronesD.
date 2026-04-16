using AbstracMethod.Factory;

VehiculoFactory trasnprote;

//  llega un pedido para repartir en san salvador 

trasnprote = new MotoFactory();
trasnprote.selecionar();
Console.WriteLine
    ("se define el tipo como" + trasnprote.GetType());

// quiero que me lleve esta caja pesada al la monta;a 
trasnprote = new CarroFactory();
trasnprote.selecionar();
Console.WriteLine
    ("se define el tipo como" + trasnprote.GetType());