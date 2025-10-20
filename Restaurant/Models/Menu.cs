using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Menu
    {
        public int NumeroMesa { get; set; }

        //Agregacion del menu de un restaurante, estas opciones existen en un menu pero puede que un cliente elija no ordenar alguna

        public Bebida Bebida { get; set; }
        public Platillo Platillo { get; set; }
        public Postre Postre { get; set; }

        public Menu(int numeroMesa, Bebida bebida, Platillo platillo, Postre postre)
        {
            NumeroMesa = numeroMesa;
            Bebida = bebida;
            Platillo = platillo;
            Postre = postre;
        }

        public override string ToString()
        {
            return $"Haz agregado una orden \n" +
                   $"Para la mesa numero {NumeroMesa} \n" +
                   $"El cliente ordeno \n" +
                   $"{Bebida} \n" +
                   $"{Platillo} \n" +
                   $"{Postre} \n";


        } 
       

    }
}
