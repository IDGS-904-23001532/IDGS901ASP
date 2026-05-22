using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IDGS904ASP.Models
{
    public class Resistencia
    {

     int primeraBanda { get; set; }

    int segundaBanda { get; set; }

    int tercerBanda { get; set; }
    Double Tolerancia { get; set; }

    Double ValorMinimo { get; set; }

    Double ValorMaximo { get; set; }

    Double Valor { get; set; }



        public Resistencia() { 

        
        
        }
    }
}