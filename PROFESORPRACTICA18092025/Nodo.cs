using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROFESORPRACTICA18092025
{
    internal class Nodo
    {
        private string nombre;
        private Nodo sgt;

        public string Nombre { get =>nombre; set => nombre = value; }
        internal Nodo Sgt { get => sgt; set => sgt = value; }
    }
}
