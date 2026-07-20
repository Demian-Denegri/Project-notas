namespace NotasApp
{
    public enum Prioridad
    {
        Baja,
        Media,
        Alta
    }

    public class Nota//clase
    {

        //constructor
        public Nota(DateTime FechaLimite, string Titulo, string Detalles, Prioridad Prioridad)
        {
            this.FechaLimite = FechaLimite;
            this.Titulo = Titulo;
            this.Detalles = Detalles;
            this.Prioridad = Prioridad;
            this.Completada = false;
        }
        //propiedades
        public int Id { get; set; }
        public DateTime FechaLimite { get; set; }
        public string Titulo { get; set; }
        public string Detalles { get; set; }
        public Prioridad Prioridad { get; set; }

        public bool Completada { get; set; }
    }
}
