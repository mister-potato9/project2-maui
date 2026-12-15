using System;
using System.Collections.Generic;
using System.Text;

namespace Projecte_2_MAUI.Modelo
{
    public class Vat
    {
        VatTipus tipus;
        double valor;

        public Vat(VatTipus tipo, double valor)
        {
            this.tipus = tipo;
            this.valor = valor;
        }

        public VatTipus Tipus { get => tipus; set => tipus = value; }
        public double Valor { get => valor; set => valor = value; }
    }
}
