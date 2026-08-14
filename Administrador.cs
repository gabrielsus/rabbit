using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rabbit
{
    public class Administrador
    {
        public int id { get; set; }
        public int matricula { get; set; }
        public string nombre { get; set; }
        public string fecha_inscripcion { get; set; }
        public string oneroso { get; set; }
        public string correo { get; set; }
        public string sanciones { get; set; }
        public string banco_id { get; set; }
        public string nombre_banco { get; set; }
    }
}
