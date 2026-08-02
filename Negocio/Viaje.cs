using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class Viaje
    {


        public enum ComboOrigen { Chile, Argentina, Peru }
        public enum ComboDestino {Japon, Australia, Inglaterra }

        private DateTime fecha_de_Viaje;

        public DateTime Fecha_de_Viaje { get => fecha_de_Viaje; set => fecha_de_Viaje = value; }

         public enum ComboCantPersonas { Uno, Dos, Tres, Cuatro}


        //public enum myEnum
        //{
        //    [System.ComponentModel.Description("1A")]
        //    One = 1,
        //    [System.ComponentModel.Description("2A")]
        //    Two = 2,
        //    [Description("3A")]
        //    Three = 3,
        //};

        
        //public enum Precios {'1000 - 2000', '3000 - 4000' }

        // private String id_viaje;
        //    private String destino;
        //    private int precio_viaje;

        //    private int cant_capacidad_pasajeros;

        //    public string Id_viaje { get => id_viaje; set => id_viaje = value; }


        //    public string Destino { get => destino; set => destino = value; }


        //    public int Precio_viaje { get => precio_viaje; set => precio_viaje = value; }


        //    public DateTime Fecha_de_embarque { get => fecha_de_embarque; set => fecha_de_embarque = value; }



        //    public int Cant_capacidad_pasajeros { get => cant_capacidad_pasajeros; set => cant_capacidad_pasajeros = value; }
        //}
    }
}
