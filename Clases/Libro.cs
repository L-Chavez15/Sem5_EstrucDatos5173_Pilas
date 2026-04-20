namespace Clases
{
    public class Libro
    {
        public string titulo;
        public string autor;
        public int anio;
        public int paginas;

        public override string ToString()
        {
            return $"-----------------------------\n" +
                   $"Titulo: {titulo} \n"+ 
                   $"Autor: {autor} \n" +
                   $"Año: {anio} \n"+
                   $"Páginas: {paginas}\n" +
                   $"-----------------------------";
        }

    }
}