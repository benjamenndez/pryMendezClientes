using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryMendezClientes
{
    internal class Vector
    {
        //declaracion de un Registro
        public struct Regcli
        {
            public Int32 Codigo;
            public string Usuario;
            public decimal Deuda;
            public decimal Limite;
        }
        //declaracion del vector
        static public Regcli[] Clientes = new Regcli[10];

        //declaracion del indice
        static public Int32 IND = 0;
    }
}
