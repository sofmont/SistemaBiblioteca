using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Modelos
{
    internal class Biblioteca
    {
        public List<Prestamo> Prestamos { get; set; }

        public Biblioteca()
        {
            Prestamos = new List<Prestamo>();
        }

        public void AgregarPrestamo(Prestamo prestamo)
        {
            Prestamos.Add(prestamo);
        }

        public void EliminarPrestamo(int indice)
        {
            if (indice >= 0 && indice < Prestamos.Count)
            {
                Prestamos.RemoveAt(indice);
            }
        }
    }
}
