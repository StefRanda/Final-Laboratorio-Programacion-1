using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabajoPracticoFinal_1
{
    internal class DatosPublicos
    {
        public struct RegistroGenero
        {

            public Int32 Codigo;
            public string Nombre;
            public string Descripcion;
        };
        public static RegistroGenero[] Generos = new RegistroGenero[10];
        public static Int32 IND;
        public static String[] Meses = new String[12]
            { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

        public static Int32[,] Visualizaciones = new Int32[10, 12];

    }
}
