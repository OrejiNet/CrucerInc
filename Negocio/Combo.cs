using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    class Combo
    {

        private int id_combo;
        private String ciudad;
        private String destino;
        private String Stock;
        private int precio_combo;
        private DateTime fecha_de_embarque;

        public int Id_combo { get => id_combo; set => id_combo = value; }
        public string Ciudad { get => ciudad; set => ciudad = value; }
        public string Destino { get => destino; set => destino = value; }
        public string Stock1 { get => Stock; set => Stock = value; }
        public int Precio_combo { get => precio_combo; set => precio_combo = value; }
        public DateTime Fecha_de_embarque { get => fecha_de_embarque; set => fecha_de_embarque = value; }
    }
}
