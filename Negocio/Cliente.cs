using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class Cliente
    {

        private String rut;
        private String nombre;
        private String apellido;
        private DateTime fechanac;
        private int celular;
        private String email;
        private String nacionalidad;



        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (value != string.Empty)
                {
                    nombre = value;
                }
                else
                    throw new ArgumentException("El campo Nombre no puede quedar vacio");
            }
        }


        public string Apellido
        {
            get { return apellido; }
            set
            {
                if (value != string.Empty)
                {
                    apellido = value;
                }
                else
                    throw new ArgumentException("El campo apellido no puede quedar vacio");
            }
        }





        public DateTime Fechanac
        {
            get { return fechanac; }
            set { fechanac = value; }
        }





        public int Celular
        {
            get { return celular; }
            set
            {
                if (value != int.MaxValue)
                {
                    celular = 0;
                }
                else
                    throw new ArgumentException("El celular no puede quedar vacio");
            }
        }




        public string Email
        {
            get { return email; }
            set
            {
                if (value != string.Empty)
                {
                    email = value;
                }
                else
                    throw new ArgumentException("El campo email no puede quedar vacio");
            }
        }





        public string Nacionalidad
        {
            get { return nacionalidad; }
            set
            {
                if (value != string.Empty)
                {
                    nacionalidad = value;
                }
                else
                    throw new ArgumentException("El campo nacionalidad no debe quedar vacio");
            }
        }




        public string Rut
        {
            get { return rut; }

            set
            {
                if (value != string.Empty)
                {
                    rut = value;
                }
                else
                    throw new ArgumentException("El campo del Rut no puede quedar vacio");
            }
        }


        public void Init()
        {
            nombre = " ";
            apellido = " ";
            fechanac = new DateTime(10 / 09 / 2018);
            celular = 0;
            email = " ";
            nacionalidad = "";
            rut = "";


        }

    }
}
