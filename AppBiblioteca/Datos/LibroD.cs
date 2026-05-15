using Exposicion.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Exposicion.Datos
{
    public class LibroD
    {
        private static List<Libro> libros = new List<Libro>();

        public void MtAgregar(Libro libro)
        {
            libros.Add(libro);
        }

        public List<Libro> MtObtenerTodos()
        {
            return libros;
        }
    }
}