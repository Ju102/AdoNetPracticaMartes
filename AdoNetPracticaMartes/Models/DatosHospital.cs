using System;
using System.Collections.Generic;
using System.Text;

namespace AdoNetPracticaMartes.Models
{
    public class DatosHospital
    {
        public List<string> DatosEmpleadoHospital { get; set; }
        public int SumaSalarial { get; set; }
        public int MediaSalarial { get; set; }
        public int NumeroPersonas { get; set; }

        public DatosHospital()
        {
            this.DatosEmpleadoHospital = new List<string>();
        }
    }
}
