using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Imagenes
{
    public class ImagenMeta
    {
        public string Nombre { get; set; }
        public string Formato { get; set; }
        public string Dimensiones { get; set; }
        public long TamanoBytes { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string RutaCompleta { get; set; }
    }
}
