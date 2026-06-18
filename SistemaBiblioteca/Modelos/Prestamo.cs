using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Modelos
{
    internal class Prestamo
    {
        public Persona Persona { get; set; }

        public Libro Libro { get; set; }

        public DateTime FechaPrestamo { get; set; }

        public Prestamo()
        {
        }

        public Prestamo(Persona persona, Libro libro)
        {
            Persona = persona;
            Libro = libro;
            FechaPrestamo = DateTime.Now;
        }
    }
}
