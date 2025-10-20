using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
  public class Platillo
    {
        public string NombrePlatillo { get; set; }
        public int PrecioPlatillo { get; set; }

        public Platillo (string nombrePlatillo, int precioPlatillo)
        {
            NombrePlatillo = nombrePlatillo;
            PrecioPlatillo = precioPlatillo;
        }

        public override string ToString()
        {
            return $"Un/a {NombrePlatillo} - con un precio de: {PrecioPlatillo} pesos ";
        }
    }
}
