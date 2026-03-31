using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepasoObjetos
{
    public class Persona
    {
        public Persona()
        {
                
        }

        //private string _nombre;
        //public string Nombre
        //{
        //    get { return _nombre; }
        //    set { _nombre = value; }
        //}

        public string Nombre { get;  private set; }

        public string Apellido { get; private set; }

        public Persona(string nombre , string apellido)
        {
            Nombre = nombre;
            Apellido = apellido;
        }

        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
        public void CambiarNombre(string nuevoNombre)
        {
            Nombre = nuevoNombre;
        }
        private int _edad;
        public int Edad
        {
            get { return _edad; }
            set
            {
                if (value < 0)
                {
                   Console.WriteLine("La edad no puede ser negativa.");
                }
                else
                {
                    _edad = value;
                }
                    
            }
        }

        


    }
}
