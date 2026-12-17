using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Projecte_2_MAUI.Modelo
{
    public abstract class Producte
    {
        int id;
        string nom;
        string descripcio;

        double preu;
        double sumaIVA;
        double totalIVA;

        ProducteTipus tipus;

        Vat vat;

        JsonElement detalls;

        protected Producte(int id, string nom, string descripcio, double preu, double sumaIVA, double totalIVA, ProducteTipus tipus, Vat vat, JsonElement detalls)
        {
            this.Id = id;
            this.Nom = nom;
            this.Descripcio = descripcio;
            this.Preu = preu;
            this.SumaIVA = sumaIVA;
            this.TotalIVA = totalIVA;
            this.Tipus = tipus;
            this.VAT = vat;
            this.Detalls = detalls;
        }

        public int Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Descripcio { get => descripcio; set => descripcio = value; }
        public double Preu { get => preu; set => preu = value; }
        public double SumaIVA { get => sumaIVA; set => sumaIVA = value; }
        public double TotalIVA { get => totalIVA; set => totalIVA = value; }
        public ProducteTipus Tipus { get => tipus; set => tipus = value; }
        public Vat VAT { get => VAT; set => VAT = value; }
        public JsonElement Detalls { get => detalls; set => detalls = value; }
    }
}
