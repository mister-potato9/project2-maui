using System;
using System.Collections.Generic;
using System.Text;

namespace Projecte_2_MAUI.Modelo
{
    public class Vat
    {
        VatTipus tipus;
        double valor;

        public Vat(VatTipus tipo)
        {
            this.tipus = tipo;
            this.valor = tipo switch
            {
                VatTipus.General => 0.21,
                VatTipus.Reduced => 0.10,
                VatTipus.SuperReduced => 0.04,


            };


        }

        public VatTipus Tipus { get => tipus; set => tipus = value; }
        public double Valor { get => valor; set => valor = value; }
    }
}
