using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_de_Estudiantes
{
    public partial class Form1 : Form
    {
        private ListaEnlazada lista = new ListaEnlazada();//creamos una instancia de la clase ListaEnlazada para gestionar la lista de estudiantes
        public Form1()
        {
            InitializeComponent();
        }
        //metodo para configurar el DataGridView al cargar el formulario, estableciendo las columnas y las propiedades necesarias para mostrar los datos de los estudiantes de manera adecuada

        private void Form1_Load(object sender, EventArgs e)
        {

            dgvEstudiantes.Columns.Add("colCarnet", "Carnet");
            dgvEstudiantes.Columns.Add("colNombre", "Nombre");
            dgvEstudiantes.Columns.Add("colCarrera", "Carrera");

            dgvEstudiantes.AllowUserToAddRows = false;//deshabilitamos la opción de agregar filas directamente en el DataGridView
            dgvEstudiantes.ReadOnly = true;//hacemos que el DataGridView de solo lectura para evitar modificaciones directas
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;//configuramos el modo de la seleccion para que se seleccione toda la fila al hacer clic en una celda
            dgvEstudiantes.MultiSelect = false;//deshabilitamos la selección múltiple para que solo se pueda seleccionar una fila a la vez
        }

        //metodo para validar que los campos de texto no estén vacíos antes de realizar cualquier operación de insercion o búsqueda

        private bool validarcampos()
        {
            if (txtCarnet.Text == "" || txtNombre.Text == "" || txtCarrera.Text == "")
            {
                MessageBox.Show("Complete Carnet, nombre y carrera.");
                return false;
            }
            return true;
        }

        //metodo para crear un nuevo objeto Estudiante a partir de los datos ingresados en los campos de texto
        private Estudiante CrearEstudiante()
        {
            return new Estudiante
            {
                Carnet = txtCarnet.Text,
                Nombre = txtNombre.Text,
                Carrera = txtCarrera.Text
            };
        }
        //metodo para mostrar los datos de los estudiantes en el DataGridView
        //limpiando primero cualquier dato existente y luego agregando cada
        //estudiante de la lista al control para su visualizacion

        private void MostrarDatos()
        {
            dgvEstudiantes.Rows.Clear();//limpiamos el DataGridView antes de mostrar los datos actualizados

            foreach (Estudiante e in lista.ObtenerTodos())
            {
                dgvEstudiantes.Rows.Add(e.Carnet, e.Nombre, e.Carrera);//agregamos cada estudiante al DataGridView
            }
        }
        //metodo para limpiar los campos de texto después de realizar una operacion
      
        private void Limpiar()
        {
            txtCarnet.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
            txtPosicion.Clear();
            txtBuscar.Clear();
            txtCarnet.Focus();
        }

        //eventos de los botones para insertar, buscar, eliminar y limpiar datos de 
        //estudiantes en la lista enlazada
        //utilizando los metodos definidos anteriormente
        //para realizar las operaciones correspondientes y actualizar
        //la visualizacion en el DataGridView
        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            if (!validarcampos())//validamos que los campos no esten vacios antes de intentar insertar un nuevo estudiante
            {
                return;
            }

            bool agregado = lista.InsertarInicio(CrearEstudiante());//intentamos insertar el nuevo estudiante al inicio de la lista
                                                                    //y almacenamos el resultado en la variable agregado

            if (agregado)//si la insercion fue exitosa
                         //actualizamos el DataGridView y
                         //limpiamos los campos de texto para preparar la interfaz
                         //para una nueva entrada
            {
                MostrarDatos();
                Limpiar();
                MessageBox.Show("Estudiante agregado al inicio de la lista.");
            }
            else
            {
                MessageBox.Show("Ya existe un estudiante con ese carnet.");
            }
        }

        private void btnPosicion_Click(object sender, EventArgs e)
        {
            int posicion;

            if (!int.TryParse(txtPosicion.Text, out posicion))//validamos que la posición ingresada sea un número entero
            {
                MessageBox.Show("Ingrese una posición válida");
                return;
            }

            Estudiante nuevo = new Estudiante//creamos un nuevo objeto Estudiante a partir
                                             //de los datos ingresados en los campos de texto
            {
                Carnet = txtCarnet.Text,
                Nombre = txtNombre.Text,
                Carrera = txtCarrera.Text
            };

            bool agregado = lista.InsertarPosicion(nuevo, posicion);//intentamos insertar el nuevo estudiante
                                                                    //en la posición especificada y almacenamos
                                                                    //el resultado en la variable agregado

            if (agregado)//si la insercion fue exitosa
                         //actualizamos el DataGridView para reflejar los cambios
                         //en la lista
            {
                MostrarDatos();
                MessageBox.Show("Insertado correctamente");
            }
            else
            {
                MessageBox.Show("No se pudo insertar");
            }
        }

        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            if (!validarcampos())//validamos que los campos no estén vacíos antes de intentar insertar un nuevo estudiante al final de la lista
            {
                return;
            }

            bool agregado = lista.InsertarFinal(CrearEstudiante());//intentamos insertar el nuevo estudiante al final de la lista y
                                                                   //almacenamos el resultado en la variable agregado

            if (agregado)//si la insercion fue exitosa
                         //actualizamos el DataGridView para reflejar los cambios
                         //en la lista y limpiamos los campos de texto para preparar
                         //la interfaz para una nueva entrada
            {
                MostrarDatos();
                Limpiar();
                MessageBox.Show("Estudiante agregado al final de la lista.");
            }
            else
            {
                MessageBox.Show("Ya existe un estudiante con ese carnet.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if(txtBuscar.Text.Trim() == "")//validamos que el campo de busqueda no este vacío antes de intentar buscar un estudiante por su carnet
            {
                MessageBox.Show("Ingrese un carnet para buscar.");
                return;
            }

            Estudiante encontrado = lista.BuscarporCarnet(txtBuscar.Text.Trim());//intentamos buscar un estudiante por su carnet utilizando el metodo
                                                                                 //BuscarporCarnet de la clase ListaEnlazada y almacenamos
                                                                                 //el resultado en la variable encontrado

            if (encontrado != null)//si se encontró un estudiante con el carnet especificado
            {
                txtCarnet.Text = encontrado.Carnet;
                txtNombre.Text = encontrado.Nombre;
                txtCarrera.Text = encontrado.Carrera;
                MessageBox.Show("Estudiante encontrado.");
            }
            else
            {
                MessageBox.Show("No se encontró un estudiante con ese carnet.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese un carnet para eliminar.");
                return;
            }

            bool eliminado = lista.EliminarporCarnet(txtBuscar.Text.Trim());//intentamos eliminar un estudiante por su carnet
                                                                            //utilizando el metodo EliminarporCarnet de la clase ListaEnlazada y almacenamos
                                                                            //el resultado en la variable eliminado

            if (eliminado)//si se elimino un estudiante con el carnet especificado
            {
                MostrarDatos();
                Limpiar();
                MessageBox.Show("Estudiante eliminado.");
            }
            else
            {
                MessageBox.Show("No se encontró un estudiante con ese carnet.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvEstudiantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)//verificamos que se haya hecho clic en una fila valida
            {
                //al hacer clic en una fila del DataGridView, se llenan los campos de texto con los datos del estudiante seleccionado para facilitar su edición o eliminación
                txtCarnet.Text = dgvEstudiantes.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvEstudiantes.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtCarrera.Text = dgvEstudiantes.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtBuscar.Text = txtCarnet.Text;
            }
        }
    }
}
