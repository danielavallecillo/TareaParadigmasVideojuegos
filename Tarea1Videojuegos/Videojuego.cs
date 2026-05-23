
namespace TareaParadigmasVideojuegos
{
    public class Videojuego
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Anio { get; set; }
        public string Consola { get; set; }
        public double Precio { get; set; }

        public override string ToString()
        {
            return Codigo + " - " + Nombre + " - PARA: " + Consola + " - PRECIO: L." + Precio;
        }
    }
}
