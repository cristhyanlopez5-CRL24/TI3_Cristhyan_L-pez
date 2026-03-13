using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Estudiantes
{
    public class ListaEnlazada
    {
        private Nodo cabeza;//propiedad para almacenar el nodo cabeza de la lista

        public bool EstaVacia()//metodo para verificar si la lista está vacía
        {
            return cabeza == null;
        }

        public int Conteo()//metodo para contar el número de nodos en la lista
        {
            int contador = 0;//variable para contar el número de nodos en la lista
            Nodo actual = cabeza;//Aqui inicia el nodo actual en la cabeza de la lista
            while (actual != null)//recorre la lista hasta el final
            {
                contador++;//incrementa el conteo por cada nodo encontrado
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            return contador;//devolver el conteo total de nodos
        }

        public bool ExisteCarnet(string carnet)//metodo para verificar si un carnet existe en la lista
        {
            Nodo actual = cabeza;//inicia el nodo actual en la cabeza de la lista
            while (actual != null)//recorre la lista hasta el final
            {
                if (actual.Dato.Carnet == carnet)//comparamos el carnet del nodo actual con el carnet buscado
                {
                    return true;//si encuentra el carnet, devuelve true
                }
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            return false;//si no encuentra el carnet, devuelve false
        }

        public bool InsertarInicio(Estudiante estudiante)//metodo para insertar un nuevo nodo al inicio de la lista
        {
            if (ExisteCarnet(estudiante.Carnet))
            {
                return false;
            }
            Nodo nuevo = new Nodo(estudiante);//crea un nuevo nodo con el estudiante proporcionado
            nuevo.Siguiente = cabeza;//el nuevo nodo apunta al nodo que actualmente es la cabeza de la lista
            cabeza = nuevo;//el nuevo nodo se convierte en la nueva cabeza de la lista
            return true;//devolvemos true para indicar que la insercion fue exitosa
        }

        public bool InsertarPosicion(Estudiante estudiante, int posicion)//metodo para insertar un nuevo nodo en una posicion especifica de la lista
        {

            if (ExisteCarnet(estudiante.Carnet))
            {
                return false;
            }
            int total = Conteo();//obtenemos el conteo total de los nodos en la lista

            if (posicion < 1 || posicion > total + 1)//verificamos si la posicion es valida
            {
                return false;//si la posicion no es valida, devolvemos false
            }
            if (posicion == 1)//si la posicion es 1, insertamos al inicio de la lista
            {
                return InsertarInicio(estudiante);
            }
            if (posicion == total + 1)//si la posicion es igual al conteo total + 1, insertamos al final de la lista
            {
                return InsertarFinal(estudiante);
            }

            Nodo nuevo = new Nodo(estudiante);//creamos un nuevo nodo con el estudiante proporcionado
            Nodo actual  = cabeza;//inicia el nodo actual en la cabeza de la lista

            for (int i = 1; i < posicion - 1; i++)//recorremos la lista hasta llegar a la posicion anterior a la posicion deseada
            {
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            nuevo.Siguiente = actual.Siguiente;//el nuevo nodo apunta al nodo que actualmente esta en la posicion deseada
            actual.Siguiente = nuevo;//el nodo actual apunta al nuevo nodo, insertando el nuevo nodo en la posicion deseada
            return true;//devolvemos true para indicar que la insercion fue exitosa
        }
        public bool InsertarFinal(Estudiante estudiante)//metodo para insertar un nuevo nodo al final de la lista
        {
            if (ExisteCarnet(estudiante.Carnet))
            {
                return false;
            }
            Nodo nuevo = new Nodo(estudiante);//creamos un nuevo nodo con el estudiante proporcionado

            if (cabeza == null)//si la lista esta vacia, el nuevo nodo se convierte en la cabeza de la lista
            {
                cabeza = nuevo;
                return true;//devolvemos true para indicar que la insercion fue exitosa
            }
            Nodo actual = cabeza;//inicia el nodo actual en la cabeza de la lista

            while (actual.Siguiente != null)//recorremos la lista hasta llegar al ultimo nodo
            {
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            actual.Siguiente = nuevo;//el ultimo nodo apunta al nuevo nodo
            return true;//devolvemos true para indicar que la insercion fue exitosa
        }

        public Estudiante BuscarporCarnet(string carnet)//metodo para buscar un estudiante por su carnet en la lista
        {
            Nodo actual = cabeza;//inicia el nodo actual en la cabeza de la lista

            while (actual != null)//recorre la lista hasta el final
            {
                if (actual.Dato.Carnet == carnet)//comparamos el carnet del nodo actual con el carnet buscado
                {
                    return actual.Dato;//si encuentra el carnet devuelve el estudiante que tiene ese carnet
                }
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            return null;//si no encuentra el carnet devuelve null
        }

        public bool EliminarporCarnet(string carnet)//metodo para eliminar un nodo por su carnet en la lista
        {
            if (cabeza == null)
            {
                return false;//si la lista esta vacia no se puede eliminar nada
            }
            if (cabeza.Dato.Carnet == carnet)//si el carnet del nodo cabeza es igual al carnet buscado eliminamos la cabeza de la lista
            {
                cabeza = cabeza.Siguiente;//la cabeza de la lista se convierte en el siguiente nodo
                return true;//devolvemos true para indicar que la eliminacion fue exitosa
            }

            Nodo actual = cabeza;//inicia el nodo actual en la cabeza de la lista

            while (actual.Siguiente != null)//recorre la lista hasta el final
            {
                if (actual.Siguiente.Dato.Carnet == carnet)//comparamos el carnet del siguiente nodo con el carnet buscado
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;//el nodo actual apunta al nodo que esta despues del nodo que se va a eliminar
                    return true;//devolvemos true para indicar que la eliminacion fue exitosa
                }
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            return false;//si no encuentra el carnet devuelve false
        }

        public List<Estudiante> ObtenerTodos()//metodo para obtener una lista de estudiantes a partir de la lista enlazada
        {
            List<Estudiante> datos = new List<Estudiante>();//creamos una nueva lista de estudiantes
            Nodo actual = cabeza;//inicia el nodo actual en la cabeza de la lista
            while (actual != null)//recorre la lista hasta el final
            {
                datos.Add(actual.Dato);//agrega el estudiante del nodo actual a la lista de estudiantes
                actual = actual.Siguiente;//lo movemos al siguiente nodo
            }
            return datos;//devolvemos la lista de estudiantes
        }
    }
}
