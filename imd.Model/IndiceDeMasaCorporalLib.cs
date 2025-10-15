using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace imd.Model
{
    public static class IndiceDeMasaCorporalLib
    {
        public static decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
        {
            return peso / (estatura * estatura);
        }
        public  static string DetEstSal(decimal imc)
        {
            if (imc < 18.25m)
            {
                return "Peso bajo";
            }
            if (imc < 25m)
            {
                return "Peso normal";
            }
            if (imc < 30m)
            {
                return "Sobrepeso";
            }
            if (imc < 40m)
            {
                return "Obesidad";
            }

            return "SUPERSOBREPESO";

        }
    }
}
