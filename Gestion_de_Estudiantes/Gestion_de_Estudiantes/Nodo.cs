using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Estudiantes
{
    //clase para representar un nodo en la lista enlazada
    public class Nodo
    {
        public Estudiante Dato;//propiedad para almacenar el siguiente nodo en la lista
        public Nodo Siguiente;//propiedad para almacenar el dato del nodo

        //constructor para inicializar el nodo con un estudiante
        public Nodo(Estudiante dato)
        {
            Dato = dato;//asignar el estudiante al nodo
            Siguiente = null;//inicializar el siguiente nodo como null
        }
    }
}
