using System;

namespace IDGS904ASP.Models
{
    public class Cinepolis
    {

        public String Nombre { get; set; }

        public int cantidadCompradores { get; set; }

        public bool tarjeta { get; set; }

        public int catidadboletos { get; set; }

        public Double resultado { get; set; }

        public int boleto { get; set; }

        public Double subtotal { get; set; }




        public void Cinepolis2()
        {

            this.boleto = 12;
            int maximoVoletos = this.cantidadCompradores * 7;
            Double descuento = 0;

            if (catidadboletos > maximoVoletos)
            {
                this.resultado = 0;

                return;
            }

            this.subtotal = this.boleto * this.catidadboletos;
            Double total = this.subtotal;


            if (this.catidadboletos > 5)
            {
                descuento = this.subtotal * 0.15;

                total = this.subtotal - descuento;
            }
            else if (this.catidadboletos >= 3)
            {
                descuento = this.subtotal * 0.10;

                total = this.subtotal - descuento;
            }


            if(this.tarjeta)
            {
                double descuentoTarjeta = total * 0.10;
                total = total - descuentoTarjeta;
            }
            

            this.resultado = total;
            this.Nombre = this.Nombre.ToUpper();

        }

    }
}

