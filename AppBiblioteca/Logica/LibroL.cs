using Exposicion.Datos;
using Exposicion.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Exposicion.Logica
{
    public class LibroL
    {
        private LibroD oLibroD = new LibroD();

        public string MtRegistrarLibro(Libro libro)
        {
            if (string.IsNullOrEmpty(libro.Titulo))
            {
                return "El título es obligatorio";
            }

            if (libro.Stock < 0)
            {
                return "El stock no puede ser negativo";
            }

            libro.Disponible = libro.Stock > 0;

            oLibroD.MtAgregar(libro);

            return "Libro registrado correctamente";
        }
    }
}