using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITIL202603.Modelos
{
    public class Producto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Stock { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public double IVA { get; set; }
    }
}
