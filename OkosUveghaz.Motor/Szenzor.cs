// Készítette: Móricz Márton
// Feladat: Egy fizikai szenzor-csomópont adatmodellje, határértékekkel és aktuális mért értékkel.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkosUveghaz.Motor
{
    public class Szenzor
    {
        public string Azonosito { get; private set; }
        public string Zona { get; private set; }
        public SzenzorTipus Tipus { get; private set; }
        public string Mertekegyseg { get; private set; }
        public decimal MinKritikusHatar { get; private set; }
        public decimal MaxKritikusHatar { get; private set; }
        public decimal MinFizikaiErtek { get; private set; }
        public decimal MaxFizikaiErtek { get; private set; }
        public decimal AktualisErtek { get; private set; }

        public Szenzor(
            string _azonosito,
            string _zona,
            SzenzorTipus _tipus,
            string _mertekegyseg,
            decimal _kezdoErtek,
            decimal _minKritikusHatar,
            decimal _maxKritikusHatar,
            decimal _minFizikaiErtek,
            decimal _maxFizikaiErtek)
        {
            Azonosito = _azonosito;
            Zona = _zona;
            Tipus = _tipus;
            Mertekegyseg = _mertekegyseg;
            AktualisErtek = _kezdoErtek;
            MinKritikusHatar = _minKritikusHatar;
            MaxKritikusHatar = _maxKritikusHatar;
            MinFizikaiErtek = _minFizikaiErtek;
            MaxFizikaiErtek = _maxFizikaiErtek;
        } // konstruktor

        // Az új szimulált érték beállítása a fizikai határok közé szorítva.
        public void ErtekFrissitese(decimal ujErtek)
        {
            if (ujErtek < MinFizikaiErtek)
            {
                AktualisErtek = MinFizikaiErtek;
            }
            else if (ujErtek > MaxFizikaiErtek)
            {
                AktualisErtek = MaxFizikaiErtek;
            }
            else
            {
                AktualisErtek = Math.Round(ujErtek, 1);
            }
        } // ErtekFrissitese
    } // class Szenzor
} // namespace
