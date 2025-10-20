using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Bebida
    {
        public string TipoBebida { get; set; }
        public int PrecioBebida { get; set; }

        public Bebida(string tipoBebida, int precioBebida) 
        {
            TipoBebida = tipoBebida;
            PrecioBebida = precioBebida;
        }

        public override string ToString()
        {
            return $"Un/a {TipoBebida} - con un precio de: {PrecioBebida} pesos ";
        }
    }
}
