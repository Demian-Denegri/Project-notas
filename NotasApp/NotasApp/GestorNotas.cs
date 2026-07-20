using System.ComponentModel.DataAnnotations.Schema;

namespace NotasApp
{

    class GestorNotas
    {
        int contador = 1;
        public List<Nota> ListaNotas = new List<Nota>();

        public void AgregarNota(DateTime FechaLimite, string Titulo, string Detalles, Prioridad Prioridad)
        {
            Nota notanueva = new Nota(FechaLimite, Titulo, Detalles, Prioridad);
            notanueva.Id = contador;
            ListaNotas.Add(notanueva);
            contador++;
        }

        public void ListarNotas()//me muestra una lista de las notas en cosnola
        {
            foreach (Nota c in ListaNotas)
            {
                Console.WriteLine();
                Console.WriteLine($" Titulo: {c.Titulo}\n Detalle: {c.Detalles}\n Prioridad: {c.Prioridad} \n Fecha Limite para ser completada: {c.FechaLimite}, Nota N {c.Id}");
                if (c.Completada)
                {
                    Console.WriteLine($"Estado : Completada");
                }
                else 
                {
                    Console.WriteLine($"Estado : Pendiente");
                }
                
            }
        }

        public void CompletarNota(int id)//marca una nota como completada
        {
            foreach (Nota c in ListaNotas)
            {
                if(id == c.Id)
                {
                    c.Completada = true;
                }
            }

        }

        public void EliminarNota (int id)//elimino una nota a eleccion
        {
            Nota NotaBorrar = null;
            foreach (Nota c in ListaNotas)
            {
                if (id == c.Id)
                {
                    NotaBorrar = c;
                }
            }
            ListaNotas.Remove(NotaBorrar);
            
        }
    }
}
