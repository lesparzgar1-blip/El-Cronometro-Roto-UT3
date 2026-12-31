//PROYECTO: EL CRONOMETRO ROTO
//Programa para gestionar expediciones,pagos, historiales e informes

//Controla si el programa sigue funcionado o termina
bool salir = false;

//Nombres de las expediciones y sus precios
string [] nombresExpediciones = {"El Santuario Olvidado", "El Templo del Tiempo", "La camara de los Sabios"};
double[] preciosExpediciones = {50, 55, 60};

//Nombres de los extras y sus precios
string[] nombresExtras = {"Ayuda del explorador", "Tiempo adicional", "Reliquia del templo"};
double[] preciosExtras = {5, 8, 7};

//Nombres de las modalidades y sus recargos
string [] nombresModalidades = {"Estandar", "Especial"};
double[]  recargos = {0, 10};


//Guarda cuantas expediciones se han realizado de cada tipo
int [,] informe = new int [3, 2];

//Guarda los nombres de las personas que realizan operaciones
List <string> historialNombres = new List<string>();

//Guarda el precio total de cada operacion
List <double> historialTotales = new List<double>();

//Guarda los justificantes de las operaciones
Dictionary <int, string> justificantes = new Dictionary<int, string>();

//Lista los dias de la semana
string[] dias = {"Lunes", "Martes","Miercoles","Jueves","Viernes","Sabado","Domingo"};

//Indica que salas estan ocupadas y cuales estan libres
string?[,] ocupadas = new string?[7, 3];


// Muestra el menu hasta que el usuario decide salir
while (salir == false)
{
MostrarMenu();


int opcion = LeerOpcion("¿Que opcion escogera?", 0, 6);

// Ejecuta la opcion que ha elegido el usuario
switch (opcion)
{
    //Crear una nueva expedicion
    case 1:
    NuevaExpedicion(nombresExpediciones, preciosExpediciones, nombresExtras, preciosExtras,
    nombresModalidades, recargos, informe, historialNombres, historialTotales, justificantes);
    break;

    //Mostrar el resumen de las operaciones
    case 2:
        Console.WriteLine("==== RESUMEN DE LA ACTIVIDAD ====");
        MostrarResumen(historialNombres, historialTotales);
    break;

    //Consultar el historial de operaciones
     case 3:
        //Muestra el historial y los justificantes
        MostrarHistorial(historialNombres, historialTotales, justificantes);
    break;

    //Mostrar el informe de expediciones
    case 4:
        MostrarInforme(informe, nombresExpediciones, nombresModalidades);
    break;

    //Gestionar las reservas
    case 5:
    GestionarReservas(dias, ocupadas, nombresExpediciones);
    break;

    //Mostrar todas las reservas
    case 6:
    MostrarTodasLasReservas(dias,ocupadas, nombresExpediciones);
    break;

    //Salir del programa
    case 0:
    // Poner salir a true para que el while termine, y mostrar el resumen final
    salir = true;
    MostrarResumen(historialNombres, historialTotales);
    Console.WriteLine("\n=== CIERRE DE SESIÓN ===");
    Console.WriteLine("Gracias por usar EL CRONÓMETRO ROTO. ¡Hasta la próxima!");
    break;

    default:
    // Controla cualquier opcion que no este contemplada en el menu
    Console.WriteLine("Opción de menú inválida.");
    break;

    }
    if(opcion != 0)
    {
        Console.WriteLine("Pulsa Enter para volver al menu");
        Console.ReadLine();
    }
}

//---METODOS DE LECTURA---

//Pide un texto y comprueba que no esté vacío
static string LeerTextoObligatorio (string mensaje)
{
    string texto = "";
    while (texto.Trim() == "")
    {
     Console.Write(mensaje); 
     texto = Console.ReadLine() ?? "";

     if (texto.Trim() == "")
        {
            Console.WriteLine("NO se ha escrito nada");
        }  
    }
    return texto.Trim();

}

// Pide una opción y comprueba que sea válida
static int LeerOpcion (string mensaje, int minimo, int maximo)
{
    int opcion = minimo - 1 ;
    bool correcto = false;

    while (!correcto ||opcion < minimo || opcion > maximo)
    {
        Console.Write(mensaje);
        correcto = int.TryParse(Console.ReadLine(), out opcion);

        if (!correcto ||opcion < minimo || opcion > maximo)
        {
            Console.WriteLine("ERROR: opción fuera de rango");
            correcto = false;
        }

    }
    return opcion;
}

// Muestra las opciones del menú principal
static void MostrarMenu()
{
Console.WriteLine("=========================");
Console.WriteLine("    EL CRONOMETRO ROTO   ");
Console.WriteLine("=========================");

Console.WriteLine("MENU PRINCIPAL");
Console.WriteLine("1.Nueva expedicion");
Console.WriteLine("2.Resumen de actividad");
Console.WriteLine($"3.Historial");
Console.WriteLine("4.Informe de actividad");
Console.WriteLine("5.Reservas");
Console.WriteLine("6.Consultar todas las reservas");
Console.WriteLine("0.Salir");

}

// Pide una cantidad de dinero y comprueba que sea correcta
static double LeerDinero(double totalApagar)
{
    double dinero = 0;
    bool correcto = false;

    while (!correcto || dinero < totalApagar)
    {
        Console.WriteLine($"Importe a pagar: {totalApagar:F2}€. Introduzca el dinero:");
        correcto = double.TryParse(Console.ReadLine(), out dinero);

        if (!correcto || dinero < 0)
        {
            Console.WriteLine("ERROR: Introduce una cantidad numerica valida y no negativa");
            correcto = false;
        }

    else if(dinero < totalApagar)
        {
        Console.WriteLine($"ERROR: Faltan {totalApagar - dinero:F2}€.");
            
        }
    }
    
    return dinero;
}

// Muestra las expediciones disponibles
static int ElegirExpedicion (string [] nombreExpediciones, double[] preciosExpediciones)
{
    Console.WriteLine("--- EXPEDICION ---");
    for (int i = 0; i < nombreExpediciones.Length; i++)
    {
        Console.WriteLine($"{i + 1}- {nombreExpediciones[i]}: {preciosExpediciones[i]:F2}€");
        
    }
    int opcionElegida = LeerOpcion("Seleccione su expedicion:", 1, nombreExpediciones.Length);
    return opcionElegida - 1;

}

// Permite elegir o quitar extras
static List<int>GestionarExtras(string[] nombresExtras , double[] preciosExtras)
{
    List<int> seleccion = new List<int>();

    int opcion = -1;

    while(opcion != 0)
    {
            Console.WriteLine("--- EXTRAS ---");

        for (int i = 0; i < nombresExtras.Length; i++)
        {
            Console.WriteLine($"{i + 1}- {nombresExtras[i]} {preciosExtras[i]:F2} ");
        }
        Console.WriteLine("Pulse 0 para terminar");
        opcion= LeerOpcion("Seleccione un extra:", 0, nombresExtras.Length);

    if (opcion >= 1 && opcion <= nombresExtras.Length)
        {
           int indice = opcion -  1;

        if (seleccion.Contains(indice))
            {
                seleccion.Remove(indice);
             Console.WriteLine($"Extra:{nombresExtras[indice]} eliminado");
            }
            else
            {
                seleccion.Add(indice);
            Console.WriteLine($"Extra:{nombresExtras[indice]} añadido");
            }
        }

        double totalExtras = 0;
        for (int i = 0; i < seleccion.Count; i++)
        {
            totalExtras += preciosExtras[seleccion[i]];
        }
        Console.WriteLine($"Extras seleccionados: {seleccion.Count}");
        Console.WriteLine($"Total provisional: {totalExtras:F2}€");
    }
    return seleccion;
}

// Crea el justificante de la operación
static string GenerarJustificante(int numOperacion, string nombreResponsable, string expedicion, List<int> extrasIndices,string[] nombresExtras,string modalidad, double totalFinal, double cambio)
{
    string justificante = "";

    justificante += $"--- JUSTIFICANTE Nº {numOperacion} ---\n";
    
    justificante += $"Responsable: {nombreResponsable}\n";
    
    justificante += $"Expedicion: {expedicion}\n";
    
    justificante += $"Modalidad: {modalidad}\n";
    
    justificante += $"Total: {totalFinal:F2}\n";
    
    justificante += $"Cambio: {cambio:F2}\n";

    justificante += $"Extra:\n";

    if (extrasIndices.Count == 0)
    {
        justificante += "NINGUNO\n";
    }
    else
    {
        for(int i = 0; i < extrasIndices.Count; i++)
        {
            justificante += $" {nombresExtras[extrasIndices[i]]}\n";
        }
    }

return justificante;
}

// Calcula el precio final de la expedición
static double calcularTotal(double precioBase, double totalExtras, double precioModalidad)
{
    double subtotal = 0;
    double descuento = 0;
    subtotal = precioBase + totalExtras + precioModalidad;

    if (subtotal >= 70)
    {
        descuento = subtotal * 0.10;
    }
    
    double totalfinal = subtotal - descuento;
    return totalfinal;
}

// Permite elegir la modalidad
static int ElegirModalidad (string [] nombres, double [] recargos)
{
    Console.WriteLine("--- MODALIDAD ---");

    for (int i = 0; i < nombres.Length; i++)
    {
        Console.WriteLine($"{i + 1}- {nombres[i]} {recargos[i]:F2}");
    }

    int opcionElegida = LeerOpcion("Seleccione su modalidad:", 1, nombres.Length);

    return opcionElegida - 1 ;
}

// Cuenta las salas que están libres
static int ContarLibres (string?[,] ocupadas, int dia)
{
    int libres = 0;

    for (int i = 0; i < ocupadas.GetLength(1); i++)
    {
        if (ocupadas [dia, i] == null)
        {
            libres++;
        }
    }
    return libres;

}

// Comprueba si una sala está libre y la reserva
static bool Reservar(string?[,] ocupadas, int dia, int sala)
{
    if (ocupadas [dia, sala] != null )
    {
        Console.WriteLine("Esa sala ya esta reservada ese dia");
        return false;
    }

    ocupadas[dia, sala] = LeerTextoObligatorio("Nombre para la reserva: ");
    Console.WriteLine("Reserva realizada");
    return true;
}

// Muestra los datos de las expediciones realizadas
static void MostrarInforme(int[,] informe, string[] expediciones, string[] modalidades)
{
    int totalSesion = 0;

    for(int f = 0; f < informe.GetLength(0); f++)
    {
        int totalFila = 0;
        Console.WriteLine(expediciones[f]);

        for ( int h = 0; h < informe.GetLength(1); h++)
        {
            Console.WriteLine($"{modalidades [h]}: {informe [f, h]}");
            totalFila += informe[f, h];
        }
        Console.WriteLine($"Total: {totalFila}");
        totalSesion += totalFila;
    }

    for (int c= 0; c < informe.GetLength(1); c++)
    {
        int totalColumna = 0;

        for (int f = 0; f < informe.GetLength(0); f++)
        {
            totalColumna += informe[f, c];
        }

        Console.WriteLine($"Total {modalidades[c]}: {totalColumna}");        
    }
    Console.WriteLine($"Total de la sesion: {totalSesion}");
}

// Muestra las operaciones anteriores
static void MostrarHistorial(List<string> nombres, List<double> totales, Dictionary<int,string> justificantes)
{
    if(nombres.Count == 0)
    {
        Console.WriteLine("Todavia no hay actividad");
        return;
    }

    // Las dos listas van a la par: la posicion i en la operacion i + 1

    for(int i = 0; i < nombres.Count; i++)
    {
        Console.WriteLine($"N {i + 1} - {nombres[i]} - {totales[i]:F2}");
    }

    int numero = -1;

    while (numero != 0)
    {
        numero = LeerOpcion("Numero de justificante ( 0 para volver):", 0, 1000);

    if (numero != 0)
    {
        if (justificantes.ContainsKey(numero))
        {
            Console.WriteLine(justificantes[numero]);
        }
        else
        {
            Console.WriteLine("No existe esa operacion");
        }
    }
    else
    {
        Console.WriteLine("Volviendo al menu principal...");          
    }   
    }
}

// Permite elegir una sala.
static int ElegirSala(string[] salas)
{
    for (int i = 0; i < salas.Length; i++)
    {
        Console.WriteLine($"{i + 1}- {salas[i]}");
    }

 int opcion = LeerOpcion ("Seleccione una sala:", 1, salas.Length);
 return opcion - 1;
} 

// Muestra los datos generales de las operaciones
static void MostrarResumen(List<string> nombres, List <double> totales)
{
    if(totales.Count == 0)
    {
        Console.WriteLine("Todavia no hay actividad");
        return;
    }

    double suma = 0;
    int max = 0; // posicion de la operacion mas cara

    for (int i = 0; i < totales.Count; i++)
    {
        suma += totales[i];
        if(totales[i] > totales[max])
        {
            max = i;
        }
    }
    Console.WriteLine($"Expediciones realizadas: {totales.Count}");
    Console.WriteLine($"Ingresos totales: {suma:F2}€");
    Console.WriteLine($"Precio medio: {suma / totales.Count:F2}€");
    Console.WriteLine($"Expedicion mas cara: {totales[max]:F2}€ ({nombres[max]})");
}

static void NuevaExpedicion(string[] nombresExpediciones, double[] preciosExpediciones, string[] nombresExtras, double[] preciosExtras,
    string[] nombresModalidades, double[] recargos, int [,] informe,
    List<string> historialNombres, List<double> historialTotales,
    Dictionary<int, string> justificantes)
{
    string nombre = LeerTextoObligatorio("Nombre del participante: ");
    int participantes = LeerOpcion("Numero de participantes (2-6): ", 2, 6);

    int expedicion = ElegirExpedicion(nombresExpediciones, preciosExpediciones);
    List<int> extras = GestionarExtras(nombresExtras, preciosExtras);
    int modalidad = ElegirModalidad(nombresModalidades, recargos);

    double precioBase = preciosExpediciones[expedicion];
    double precioExtra = 0;
    for (int i = 0; i < extras.Count; i++)
    {
        precioExtra += preciosExtras[extras[i]];
    }
    double precioModalidad = recargos[modalidad];
    double subtotal = precioBase + precioExtra + precioModalidad;
    double total = calcularTotal(precioBase, precioExtra, precioModalidad);
    double descuento = subtotal - total;

    string desglose = $"Base: {precioBase:F2}€ Extras: {precioExtra:F2}€ Modalidad: {precioModalidad:F2}€\n"
        + $"Subtotal: {subtotal:F2}€ Descuento: {descuento:F2}€\n";
    Console.WriteLine("--- DESGLOSE ---");
    Console.WriteLine(desglose);

    double entregado = LeerDinero(total);
    double cambio = entregado - total;
    int operacion = historialNombres.Count + 1;

    string justificante = GenerarJustificante(operacion, nombre, nombresExpediciones[expedicion],
        extras, nombresExtras, nombresModalidades[modalidad], total, cambio);
    justificante += $"Participantes: {participantes}\n" + desglose + $"Entregado: {entregado:F2}€\n";

    informe[expedicion, modalidad]++;
    historialNombres.Add(nombre);
    historialTotales.Add(total);
    justificantes.Add(operacion, justificante);

    Console.WriteLine(justificante);
}

// Gestiona la creación de una nueva expedición
static void GestionarReservas(string[] dias, string?[,] ocupadas, string[] nombresExpediciones)
{
    Console.WriteLine("==== RESERVAS DE LA SEMANA ====");

    for (int i = 0; i < dias.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {dias[i]}: {ContarLibres(ocupadas, i)} salas disponibles");
    }

    int dia = LeerOpcion("Seleccione un dia:", 1, dias.Length) - 1;

    MostrarDisponibilidad(ocupadas, nombresExpediciones, dia);

    Console.WriteLine("1. Realizar reserva");
    Console.WriteLine("2. Cancelar reserva");
    Console.WriteLine("0. Volver");

    int opcion = LeerOpcion("Seleccione una opcion:" , 0, 2);

    if(opcion == 0)
    {
        return;
    }

    int sala = ElegirSala(nombresExpediciones);

    if (opcion == 1)
    {
        if(ContarLibres(ocupadas, dia) == 0)
        {
            Console.WriteLine("No quedan salas disponibles ese dia");
            return;
        }

        Reservar(ocupadas, dia, sala);
    }
    else if (opcion == 2)
    {
        CancelarReserva(ocupadas, dia, sala);
    }

    MostrarDisponibilidad(ocupadas, nombresExpediciones, dia);
    Console.WriteLine($" Salas Disponible: {ContarLibres(ocupadas, dia)}");
}

// Muestra las salas libres y ocupadas
static void MostrarDisponibilidad(string?[,] ocupadas, string [] nombresExpediciones, int dia)
{
    Console.WriteLine($"==== DISPONIBILIDAD DEL {dia + 1} ====");

    for(int i = 0; i < nombresExpediciones.Length; i++)
    {
        if(ocupadas[dia, i] != null)
        {
            Console.WriteLine($"{nombresExpediciones[i]} - OCUPADA");
        }
        else
        {
            Console.WriteLine($"{nombresExpediciones[i]} - LIBRE");
        }
    }
}

// Cancela una reserva existente
static void CancelarReserva(string?[,] ocupadas, int dia, int sala)
{
    if(ocupadas[dia, sala] != null)
    {
        ocupadas[dia, sala] = null;
        Console.WriteLine("Reserva cancelada correctamente");
    }
    else
    {
        Console.WriteLine("No existe ninguna reserva en la sala");
    }
}

// Muestra las reservas de todos los días
static void MostrarTodasLasReservas(string[] dias,string?[,] ocupadas, string[] nombresExpediciones)
{
    bool hayReservas = false;

    for (int f = 0; f < ocupadas.GetLength(0); f++)
    {
        Console.WriteLine($" --- {dias[f]} ---");

        for(int c= 0; c < ocupadas.GetLength(1); c++)
        {
            if (ocupadas[f, c] != null)
            {
                Console.WriteLine($"Sala: {nombresExpediciones[c]} - Reservada por {ocupadas[f, c]} - OCUPADA");
                hayReservas = true;
            }
        }
    }

    if (!hayReservas)
    {
        Console.WriteLine("No hay ninguna reserva registrada");
    }
}

