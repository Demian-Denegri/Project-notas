using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
namespace NotasApp
{

    class GestorNotas
    {
        private string connectionString = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build()
            .GetConnectionString("NotasApp");

        public void MostrarMenu()//muestro el menu
        {
            Console.WriteLine("----------------");
            Console.WriteLine("1. Agregar Nota");
            Console.WriteLine("2. Lista Notas");
            Console.WriteLine("3. Completar nota");
            Console.WriteLine("4. Eliminar nota");
            Console.WriteLine("0. Salir");
            Console.WriteLine("----------------");
        }
        public int PedirOpcion()// verifico que el valor ingresado es valido y corresponde a una opcion del menu, dsp lo devuelvo
        {
            int opcion = 9999;

            MostrarMenu();

            do
            {
                try
                {
                    opcion = Convert.ToInt16(Console.ReadLine());
                    if (opcion < 0 || opcion > 4)
                    {
                        Console.WriteLine("Seleccione alguna de las opciones indicadas");
                        MostrarMenu();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Seleccione alguna de las opciones indicadas");
                }

            } while (opcion < 0 || opcion > 4);
            return opcion;
        }


        public void AgregarNota(DateTime FechaLimite, string Titulo, string Detalles, Prioridad Prioridad)//para agregar una nota nueva
        {
            using (SqlConnection conexion = new SqlConnection(connectionString)) //le doy la data para que se conecte a la bd
            {
                conexion.Open();// abro la conexion

                string agregar = "INSERT INTO NOTAS (FechaLimite, Titulo, Detalles, Prioridad, Completado) VALUES (@FechaLimite,@Titulo,@Detalles,@Prioridad,@Completado)"; //el codigo sql que voy a ejecutar
                SqlCommand commadn = new SqlCommand(agregar, conexion);//meto lo que tengo en agregar en un sobre para que se mande x lo qeu defini en conexion
                commadn.Parameters.AddWithValue("@FechaLimite", FechaLimite);
                commadn.Parameters.AddWithValue("@Titulo", Titulo);
                commadn.Parameters.AddWithValue("@Detalles", Detalles);
                commadn.Parameters.AddWithValue("@Prioridad", Prioridad.ToString());
                commadn.Parameters.AddWithValue("@Completado", false);
                commadn.ExecuteNonQuery();//envio el comando(envio el sobre a la BD)
            }
        }

        public void ListarNotas()//me muestra una lista de las notas en cosnola
        {
            //todo esto solo pa leer las coasas de la BD
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                string sql = "SELECT * FROM NOTAS";
                SqlCommand command = new SqlCommand(sql, conexion);
                SqlDataReader lector = command.ExecuteReader();
                //logica de la consulta
                while (lector.Read())
                {
                    Console.WriteLine("----------------");
                    string Titulo = lector.GetString("Titulo");
                    string Detalles = lector.GetString("Detalles");
                    string Prioridad = lector.GetString("Prioridad");
                    bool Completado = lector.GetBoolean("Completado");
                    DateTime FechaLimite = lector.GetDateTime("FechaLimite");
                    int id = lector.GetInt32("Id");
                    Console.WriteLine($" Titulo: {Titulo}\n Detalle: {Detalles}\n Prioridad: {Prioridad} \n Fecha Limite para ser completada: {FechaLimite}, Nota N {id}");
                    if (Completado)
                    {
                        Console.WriteLine("Estado: Completada");
                    }
                    else
                    {
                        Console.WriteLine("Estado: Pendiente");
                    }

                }

            }
        }


        public void CompletarNota(int completarNota)//marca una nota como completada
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))// creo la conexion
            {
                conexion.Open();// abro la conexion
                string actualizar = "UPDATE NOTAS SET Completado = 1 WHERE Id = @Id";// el SQL: "poné Completado en true, en la fila donde el Id coincida"
                SqlCommand command = new SqlCommand(actualizar, conexion);// empaqueto ese SQL para mandarlo por esta conexión
                command.Parameters.AddWithValue("@Id", completarNota);// relleno el casillero @Id con el número de nota que me pasaron, declaro @Id con el valor que metio el loco
                command.ExecuteNonQuery();// disparo la ejecuccion hacia la BD
                Console.WriteLine("CAMBIOS REALIZADOS CON EXITO");
            }

        }


        public void EliminarNota(int id)//elimino una nota a eleccion
        {

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                string eliminar = "DELETE FROM NOTAS WHERE Id = @Id";
                SqlCommand command = new SqlCommand(eliminar, conexion);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
                Console.WriteLine("ACCIONES REALIZADAS");
            }

        }
    }
}
