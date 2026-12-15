using System;
using System.Collections.Generic;
using System.Text;

namespace Projecte_2_MAUI.Modelo
{
    public class DetallLlibre : Detalls
    {
        string Editorial;
        string isbn;

        public DetallLlibre(string editorial, string isbn)
        {
            Editorial1 = editorial;
            ISBN = isbn;
        }

        public string Editorial1 { get => Editorial; set => Editorial = value; }
        public string ISBN { get => ISBN; set => ISBN = value; }
    }
}
