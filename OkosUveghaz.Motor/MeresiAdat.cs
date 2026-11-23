// Készítette: Móricz Márton
// Feladat: Egyetlen rögzített mérés adatszerkezete adatbázisba és JSON fájlba mentéshez.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkosUveghaz.Motor
{
    public class MeresiAdat
    {
        public int Id { get; set; }
        public string SzenzorAzonosito { get; set; } = string.Empty;
        public string Zona { get; set; } = string.Empty;
        public SzenzorTipus Tipus { get; set; }
        public decimal Ertek { get; set; }
        public string Mertekegyseg { get; set; } = string.Empty;
        public DateTime Idobelyeg { get; set; }
        public bool KritikusE { get; set; }
    } // class MeresiAdat
} // namespace
