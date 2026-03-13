using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_Imagenes
{
    public partial class Form1 : Form
    {
        private LinkedList<ImagenMeta> lista = new LinkedList<ImagenMeta>();// Lista para almacenar los metadatos de las imagenes
        private ImagenMeta imagenTemporal = null;// Variable temporal para almacenar la imagen seleccionada antes de agregarla a la lista

        public Form1()
        {
            InitializeComponent();
        }
        // Configuración inicial del DataGridView y los TextBox
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvImagenes.Columns.Clear();

            dgvImagenes.Columns.Add("colNombre", "Nombre");
            dgvImagenes.Columns.Add("colFormato", "Formato");
            dgvImagenes.Columns.Add("colDimensiones", "Dimensiones");
            dgvImagenes.Columns.Add("colTamano", "Tamaño");
            dgvImagenes.Columns.Add("colFecha", "Fecha");
            dgvImagenes.Columns.Add("colRuta", "Ruta");

            dgvImagenes.AllowUserToAddRows = false;
            dgvImagenes.ReadOnly = true;
            dgvImagenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvImagenes.MultiSelect = false;

            txtNombre.ReadOnly = true;
            txtFormato.ReadOnly = true;
            txtDimensiones.ReadOnly = true;
            txtTamano.ReadOnly = true;
            txtFecha.ReadOnly = true;
        }
        // Configuración del OpenFileDialog para seleccionar imágenes
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Selecciona una imagen";// Título del diálogo
            openFileDialog1.Filter = "Archivos de imagen| *.jpg;*.jpeg;*.png;*.bmp;*.gif";// Filtro para mostrar solo archivos de imagen

            if (openFileDialog1.ShowDialog() == DialogResult.OK)// Si el usuario selecciona una imagen y hace clic en "Aceptar"
            {
                string ruta = openFileDialog1.FileName;// Obtengo la ruta completa de la imagen seleccionada

                imagenTemporal = LeerMetadatos(ruta);// Leo los metadatos de la imagen y los almaceno en la variable temporal
                CargarCampos(imagenTemporal);// Cargo los metadatos en los TextBox para mostrar la información al usuario
                MostrarVistaPrevia(ruta);// Muestro una vista previa de la imagen seleccionada en el PictureBox
            }
        }
        private ImagenMeta LeerMetadatos(string ruta)// Método para leer los metadatos de la imagen utilizando la clase Image y FileInfo
        {
            FileInfo archivo = new FileInfo(ruta);// Creo un objeto FileInfo para obtener información del archivo

            using (Image img = Image.FromFile(ruta))// Creo un objeto Image para obtener información de la imagen
            {
                return new ImagenMeta// Retorno un nuevo objeto ImagenMeta con los metadatos obtenidos
                {
                    Nombre = Path.GetFileNameWithoutExtension(ruta),// Obtengo el nombre del archivo sin la extensión
                    Formato = Path.GetExtension(ruta).Replace(".", "").ToUpper(),// Obtengo la extensión del archivo, la convierto a mayúsculas y elimino el punto
                    Dimensiones = img.Width + " x " + img.Height,// Obtengo las dimensiones de la imagen en formato "Ancho x Alto"
                    TamanoBytes = archivo.Length,// Obtengo el tamaño del archivo en bytes
                    FechaModificacion = archivo.LastWriteTime,// Obtengo la fecha de última modificación del archivo
                    RutaCompleta = ruta// Almaceno la ruta completa de la imagen para futuras referencias
                };
            }
        }
        // Método para cargar los metadatos en los TextBox
        private void CargarCampos(ImagenMeta meta)
        {
            if (meta == null)
                return;

            txtNombre.Text = meta.Nombre;
            txtFormato.Text = meta.Formato;
            txtDimensiones.Text = meta.Dimensiones;
            txtTamano.Text = meta.TamanoBytes.ToString();
            txtFecha.Text = meta.FechaModificacion.ToString("dd/MM/yyyy HH:mm");
            txtRuta.Text = meta.RutaCompleta;
        }

        private ImagenMeta Clonar(ImagenMeta meta)
        {
            return new ImagenMeta// Retorno un nuevo objeto ImagenMeta con los mismos valores que el objeto original
            {
                Nombre = meta.Nombre,// Copio el nombre del archivo
                Formato = meta.Formato,// Copio el formato del archivo
                Dimensiones = meta.Dimensiones,// Copio las dimensiones de la imagen
                TamanoBytes = meta.TamanoBytes,// Copio el tamaño del archivo en bytes
                FechaModificacion = meta.FechaModificacion,// Copio la fecha de última modificación del archivo
                RutaCompleta = meta.RutaCompleta// Copio la ruta completa de la imagen
            };
        }

        private void MostrarVistaPrevia(string ruta)// Método para mostrar una vista previa de la imagen seleccionada en el PictureBox
        {
            if (picImagen.Image != null)// Si el PictureBox ya tiene una imagen cargada
            {
                picImagen.Image.Dispose();// Libero los recursos de la imagen anterior para evitar problemas de memoria
            }

            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))// Abro un flujo de archivo para leer la imagen seleccionada
            using (Image img = Image.FromStream(fs))// Creo un objeto Image a partir del flujo de archivo para mostrar la imagen sin bloquear el archivo original
            {
                picImagen.Image = new Bitmap(img);// Asigno una nueva instancia de Bitmap al PictureBox para mostrar la imagen seleccionada
            }
        }

        private bool ExisteNombre(string nombre)
        {
            foreach (ImagenMeta item in lista)
            {
                if (item.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))// Comparo el nombre de cada imagen en la lista con el nombre proporcionado, ignorando mayúsculas y minúsculas
                {
                    return true;// Si encuentro una coincidencia, retorno true indicando que el nombre ya existe en la lista
                }
            }
            return false;// Si no encuentro ninguna coincidencia, retorno false indicando que el nombre no existe en la lista
        }

        private LinkedListNode<ImagenMeta> ObtenerNodoPosicion(int posicion)// Método para obtener el nodo en una posición específica de la lista enlazada
        {
            LinkedListNode<ImagenMeta> actual = lista.First;// Inicio desde el primer nodo de la lista
            int contador = 1;// Inicializo un contador para llevar la cuenta de la posición actual

            while (actual != null)// Mientras el nodo actual no sea nulo
            {
                if (contador == posicion)// Si el contador coincide con la posición deseada
                {
                    return actual;// Retorno el nodo actual
                }
                actual = actual.Next;// Avanzo al siguiente nodo de la lista
                contador++;// Incremento el contador para la siguiente iteración
            }
            return null;// Si no encuentro la posición deseada, retorno null indicando que no se encontró el nodo
        }
        private bool InsertarEnPosicion(ImagenMeta meta, int posicion)// Método para insertar un nuevo nodo con los metadatos de la imagen en una posición específica de la lista enlazada
        {
            if (posicion < 1 || posicion > lista.Count + 1)// Verifico si la posición es válida (entre 1 y el número de nodos + 1)
            {
                return false;// Si la posición no es válida, retorno false indicando que no se pudo insertar el nodo
            }

            if (posicion == 1)// Si la posición es 1, inserto el nodo al inicio de la lista
            {
                lista.AddFirst(meta);// Agrego el nuevo nodo al inicio de la lista
                return true;
            }
            if (posicion == lista.Count + 1)// Si la posición es igual al número de nodos + 1, inserto el nodo al final de la lista
            {
                lista.AddLast(meta);// Agrego el nuevo nodo al final de la lista
                return true;
            }

            LinkedListNode<ImagenMeta> nodo = ObtenerNodoPosicion(posicion);// Obtengo el nodo anterior a la posición deseada

            if (nodo != null)// Si el nodo anterior existe, inserto el nuevo nodo antes de ese nodo
            {
                lista.AddBefore(nodo, meta);// Agrego el nuevo nodo antes del nodo obtenido
                return true;
            }
            return false;
        }

        private ImagenMeta BuscarPorNombres(String nombre)
        {
            foreach (ImagenMeta item in lista)// Recorro cada nodo de la lista enlazada para buscar una imagen por su nombre
            {
                if (item.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))// Comparo el nombre de cada imagen con el nombre proporcionado, ignorando mayúsculas y minúsculas
                {
                    return item;// Si encuentro una coincidencia, retorno el objeto ImagenMeta correspondiente a esa imagen
                }
            }
            return null;// Si no encuentro ninguna coincidencia, retorno null indicando que no se encontró la imagen con el nombre proporcionado
        }

        private bool EliminarPorNombre(string nombre)
        {
            LinkedListNode<ImagenMeta> actual = lista.First;// Inicio desde el primer nodo de la lista
            while (actual != null)// Mientras el nodo actual no sea nulo
            {
                if (actual.Value.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))// Comparo el nombre de cada imagen con el nombre proporcionado, ignorando mayúsculas y minúsculas
                {
                    lista.Remove(actual);// Si encuentro una coincidencia, elimino el nodo actual de la lista
                    return true;// Retorno true indicando que se eliminó la imagen con el nombre proporcionado
                }
                actual = actual.Next;// Avanzo al siguiente nodo de la lista
            }
            return false;// Si no encuentro ninguna coincidencia, retorno false indicando que no se encontró la imagen con el nombre proporcionado para eliminarla
        }
        private void MostrarDatos()
        {
            dgvImagenes.Rows.Clear();// Limpio las filas del DataGridView para mostrar los datos actualizados
            foreach(ImagenMeta item in lista)
            {
                dgvImagenes.Rows.Add(item.Nombre,
                    item.Formato,
                    item.Dimensiones,
                    item.TamanoBytes,
                    item.FechaModificacion.ToString("dd/MM/yyyy HH:mm"),// Agrego una nueva fila al DataGridView con los metadatos de cada imagen en la lista
                item.RutaCompleta);
            };
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtFormato.Clear();
            txtDimensiones.Clear();
            txtTamano.Clear();
            txtFecha.Clear();
            txtPosicion.Clear();
            txtBuscar.Clear();

            if (picImagen.Image != null)
            {
                picImagen.Image.Dispose();
                picImagen.Image = null;
            }

            imagenTemporal = null;
        }

        private void InsertarInicio_Click(object sender, EventArgs e)
        {
            if (imagenTemporal == null)
            {
                MessageBox.Show("Primero seleccione una imagen.");
                return;
            }

            if (ExisteNombre(imagenTemporal.Nombre))
            {
                MessageBox.Show("Ya existe una imagen con ese nombre.");
                return;
            }

            lista.AddFirst(Clonar(imagenTemporal));
            MostrarDatos();
            MessageBox.Show("Imagen insertada al inicio.");
        }

        private void btnInsertarPosicion_Click(object sender, EventArgs e)
        {
            if (imagenTemporal == null)
            {
                MessageBox.Show("Primero seleccione una imagen.");
                return;
            }

            if (ExisteNombre(imagenTemporal.Nombre))
            {
                MessageBox.Show("Ya existe una imagen con ese nombre.");
                return;
            }

            int posicion;

            if (!int.TryParse(txtPosicion.Text.Trim(), out posicion))
            {
                MessageBox.Show("Ingrese una posición válida.");
                return;
            }

            bool agregado = InsertarEnPosicion(Clonar(imagenTemporal), posicion);

            if (agregado)
            {
                MostrarDatos();
                MessageBox.Show("Imagen insertada en la posición indicada.");
            }
            else
            {
                MessageBox.Show("No se pudo insertar. Revise la posición.");
            }
        }

        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            if (imagenTemporal == null)
            {
                MessageBox.Show("Primero seleccione una imagen.");
                return;
            }

            if (ExisteNombre(imagenTemporal.Nombre))
            {
                MessageBox.Show("Ya existe una imagen con ese nombre.");
                return;
            }

            lista.AddLast(Clonar(imagenTemporal));
            MostrarDatos();
            MessageBox.Show("Imagen insertada al final.");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre de la imagen a buscar.");
                return;
            }

            ImagenMeta encontrada = BuscarPorNombres(txtBuscar.Text.Trim());

            if (encontrada != null)
            {
                CargarCampos(encontrada);

                if (File.Exists(encontrada.RutaCompleta))
                    MostrarVistaPrevia(encontrada.RutaCompleta);

                MessageBox.Show("Registro encontrado.");
            }
            else
            {
                MessageBox.Show("No se encontró la imagen.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre de la imagen a eliminar.");
                return;
            }

            bool eliminado = EliminarPorNombre(txtBuscar.Text.Trim());

            if (eliminado)
            {
                MostrarDatos();
                Limpiar();
                MessageBox.Show("Registro eliminado correctamente.");
            }
            else
            {
                MessageBox.Show("No se encontró la imagen a eliminar.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvImagenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex == 0)
            {
                string nombre = dgvImagenes.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtBuscar.Text = nombre;

                ImagenMeta encontrada = BuscarPorNombres(nombre);

                if (encontrada != null)
                {
                    CargarCampos(encontrada);
                    if (File.Exists(encontrada.RutaCompleta))
                        MostrarVistaPrevia(encontrada.RutaCompleta);
                }
            }
        }
    }
}
