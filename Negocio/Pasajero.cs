using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    class Pasajero
    {


        private String Rutpasajero;
        private String nombre_pasajero;



        public string rutpasajero
        {
            get { return Rutpasajero; }

            set
            {
                if (value != string.Empty)
                {
                    Rutpasajero = value;
                }
                else
                    throw new ArgumentException("El campo del Rut no puede quedar vacio");
            }
        }



        public string Nombre_pasajero
        {
            get { return nombre_pasajero; }
            set
            {
                if (value != string.Empty)
                {
                    nombre_pasajero = value;
                }
                else
                    throw new ArgumentException("El campo Nombre no puede quedar vacio");
            }
        }







    }
}
