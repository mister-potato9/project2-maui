using System;
using System.Collections.Generic;
using System.Text;

namespace Projecte_2_MAUI.Modelo
{
    public class DetallCurs: Detalls
    {
        int duracioEnMinuts;

        public DetallCurs(int duracioEnMinuts)
        {
            DuracioEnMinuts = duracioEnMinuts;
        }

        public int DuracioEnMinuts { get => DuracioEnMinuts; set => DuracioEnMinuts = value; }
    }
}
