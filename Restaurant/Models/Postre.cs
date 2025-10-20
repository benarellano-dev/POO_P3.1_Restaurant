using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Postre
    {
        public string TipoPostre { get; set; }
        public int PrecioPostre { get; set; }

        public Postre(string tipoPostre, int precioPostre) 
        { 
        TipoPostre = tipoPostre;
        PrecioPostre = precioPostre;
        }

        public override string ToString()
        {
            return $"Un/a {TipoPostre} - con un precio de: {PrecioPostre} pesos ";
        }
    }
}
