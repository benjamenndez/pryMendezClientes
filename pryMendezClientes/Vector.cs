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

        static public void OrdenarPorCodigoAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {



                i = 0;


                while (i < IND - 1)
                {

                    if (Clientes[i].Codigo > Clientes[i + 1].Codigo)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
        static public void OrdenarPorCodigoDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {



                i = 0;


                while (i < IND - 1)
                {

                    if (Clientes[i].Codigo < Clientes[i + 1].Codigo)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
        static public void OrdenarPorNombreAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {

                i = 0;

                while (i < IND - 1)
                {

                    if (Clientes[i].Usuario.CompareTo(Clientes[i + 1].Usuario) > 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }

        }
        static public void OrdenarPorNombreDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {

                i = 0;

                while (i < IND - 1)
                {

                    if (Clientes[i].Usuario.CompareTo(Clientes[i + 1].Usuario) < 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }


        }
        static public void OrdenarPorLimiteAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {



                i = 0;


                while (i < IND - 1)
                {

                    if (Clientes[i].Limite > Clientes[i + 1].Limite)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
        static public void OrdenarPorLimiteDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {



                i = 0;


                while (i < IND - 1)
                {

                    if (Clientes[i].Limite > Clientes[i + 1].Limite)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
        static public void OrdenarPorDeudaAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {

                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].Deuda > Clientes[i + 1].Deuda)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
        static public void OrdenarPorDeudaDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            Regcli Aux;
            while (c < IND - 1)
            {

                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].Deuda > Clientes[i + 1].Deuda)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;

                    }
                    i++;
                }
                c++;

            }
        }
    }
}
