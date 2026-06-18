using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Modelos
{
    internal class Persona
    {
        public string Nombre { get; set; }
        public string Matricula { get; set; }

        public Persona()
        {
        }

        public Persona(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
        }
        public override string ToString()
        {
            return Nombre;
        }
    }
}