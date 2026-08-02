using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    class Compra
    {

        private String Idcompra;
        private int totalCompra;
        private DateTime fecha_compra;



        public string id_compra
        {
            get { return Idcompra; }
            set
            {
                if (value != string.Empty)
                {
                    Idcompra = value;
                }
                else
                    throw new ArgumentException("el id de la compra no puede quedar vacio");
            }
        }

        public int TotalCompra
        {


            get { return totalCompra; }
            set
            {
                if (value != int.MaxValue)
                {
                    totalCompra = 0;
                }
                else
                    throw new ArgumentException("El celular no puede quedar vacio");
            }
        }

        public DateTime Fecha_compra { get => fecha_compra; set => fecha_compra = value; }
    }
}
