using NotasApp;
int opcion = 9999, borrar, completar;
DateTime FechaLimite = DateTime.Now;
string Titulo, Detalles;
Prioridad Prioridad = Prioridad.Baja;
bool fechaValida = false, prioridadValida = false;


GestorNotas gestor = new GestorNotas();
do
{
    Console.WriteLine("----------------");
    Console.WriteLine("1. Agregar Nota");
    Console.WriteLine("2. Lista Notas");
    Console.WriteLine("3. Completar nota");
    Console.WriteLine("4. Eliminar nota");
    Console.WriteLine("0. Salir");
    Console.WriteLine("----------------");
    opcion = Convert.ToInt16(Console.ReadLine());

    switch (opcion)
    {
        case 1:


            Console.WriteLine("Ingresa la Fecha Limite para completar la tarea(dd/mm/aaaa)");
            fechaValida = false;
            do
            {
                try
                {
                    FechaLimite = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    fechaValida = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("EL FORMATO TIENE QUE SER dd/MM/yyyy EJ: 05/09/2000");
                }
            }
            while (!fechaValida);
            Console.WriteLine("Ingresa El Titulo de la tarea");
            Titulo = Console.ReadLine();
            Console.WriteLine("Ingresa El Detalle de la tarea");
            Detalles = Console.ReadLine();

            Console.WriteLine("Ingrese Prioridad: (Baja/Media/Alta):");
            prioridadValida = false;
            do
            {
                try
                {
                    Prioridad = (Prioridad)Enum.Parse(typeof(Prioridad), Console.ReadLine(), true);
                    prioridadValida = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LA PRIORIDAD DEBE SER Baja/Media/Alta");
                }
            } while (!prioridadValida);
            gestor.AgregarNota(FechaLimite, Titulo, Detalles, Prioridad);
            break;
        case 2:
            gestor.ListarNotas();
            break;
        case 3:
            Console.WriteLine("Ingresa El Numero de la nota a Completar");
            completar = Convert.ToInt32(Console.ReadLine());
            gestor.CompletarNota(completar);
            break;
        case 4:
            Console.WriteLine("Ingresa El Numero de la nota a eliminar");
            borrar = Convert.ToInt32(Console.ReadLine());
            gestor.EliminarNota(borrar);
            break;
        case 0:
            Console.WriteLine("Saliendo......");
            break;
        default:
            Console.WriteLine("INGRESE UNA OPCIN VALIDA");
            break;

    }


} while (opcion != 0);
