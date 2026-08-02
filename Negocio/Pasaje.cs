using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class Pasaje
    {

        //private int numero_dormitorio;
        //private String idPasaje;
        //private String nombre_tutor;
        public String rut;

        public string Rut { get => rut; set => rut = value; }
        public enum ComboNacionalidad  {SERVIPAG};



        //public int Numero_dormitorio
        //{


        //    get { return numero_dormitorio; }
        //    set
        //    {
        //        if (value != int.MaxValue)
        //        {
        //            numero_dormitorio = 0;
        //        }
        //        else
        //            throw new ArgumentException("el numero de dormitorio no puede quedar vacio");
        //    }
        //}




        //    public string Nombre_tutor
        //    {
        //        get { return nombre_tutor; }
        //        set
        //        {
        //            if (value != string.Empty)
        //            {
        //                nombre_tutor = value;
        //            }
        //            else
        //                throw new ArgumentException("El campo Nombre no puede quedar vacio");
        //        }
        //    }

        //    public string IdPasaje { get => idPasaje; set => idPasaje = value; }
        //}
    }
}
