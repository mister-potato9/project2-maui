using System;
using System.Collections.Generic;
using System.Text;

namespace Projecte_2_MAUI.Modelo
{
    public class DetallManufactura :Detalls
    {
        int pesGrams;

        int LlargadaCm;

        int ProfunditatCm;

        int AlturaCm;

        public DetallManufactura(int pesGrams, int llargadaCm, int profunditatCm, int alturaCm)
        {
            PesGrams = pesGrams;
            LlargadaCm1 = llargadaCm;
            ProfunditatCm1 = profunditatCm;
            AlturaCm1 = alturaCm;
        }

        public int PesGrams { get => PesGrams; set => PesGrams = value; }
        public int LlargadaCm1 { get => LlargadaCm; set => LlargadaCm = value; }
        public int ProfunditatCm1 { get => ProfunditatCm; set => ProfunditatCm = value; }
        public int AlturaCm1 { get => AlturaCm; set => AlturaCm = value; }
    }
}
