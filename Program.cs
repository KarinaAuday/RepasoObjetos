namespace RepasoObjetos
{
    public class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona();
            string nombre = persona.Nombre;
            Console.WriteLine(nombre);
            persona.Edad = -1;
            Persona persona2 = new Persona("Juan", "Perez");
        }
    }
}
