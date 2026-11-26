// Készítette: Móricz Márton
// Feladat: A szenzorhálózat központi szimulációs és matematikai logikája (DLL).
//          Tartalmazza a saját delegáltat, a kritikus riasztási eseményt és a mérő metódusokat.

using System;
using System.Collections.Generic;

namespace OkosUveghaz.Motor
{
    // Saját delegált típus a kritikus mérési riasztások továbbításához.
    public delegate void RiasztasKezeloDelegalt(MeresiAdat adat, string uzenet);

    public class SzimulaciosMotor
    {
        private readonly List<Szenzor> szenzorok = new List<Szenzor>();
        private readonly Random veletlen = new Random();

        // Esemény, amely kritikus határérték-átlépés esetén váltódik ki.
        public event RiasztasKezeloDelegalt KritikusErtekEsemeny;

        // Csak olvasható hozzáférés a szenzorok listájához.
        public IReadOnlyList<Szenzor> Szenzorok
        {
            get { return szenzorok.AsReadOnly(); }
        }

        public void SzenzorHozzaadas(Szenzor ujSzenzor)
        {
            if (ujSzenzor != null)
            {
                szenzorok.Add(ujSzenzor);
            }
        } // SzenzorHozzaadas

        // Strukturált keresés beépített Func delegálttal (while ciklus, korai return nélkül).
        public Szenzor SzenzorKeres(Func<Szenzor, bool> feltetel)
        {
            Szenzor talalat = null;
            int index = 0;

            while (index < szenzorok.Count && talalat == null)
            {
                if (feltetel(szenzorok[index]))
                {
                    talalat = szenzorok[index];
                }
                index++;
            } // while

            return talalat;
        } // SzenzorKeres

        // Matematikai szimuláció: valósághű elmozdulás (véletlen bolyongás) az előző mért értékből kiindulva.
        public decimal KovetkezoErtekSzamitasa(Szenzor szenzor)
        {
            decimal maxKilenges;

            if (szenzor.Tipus == SzenzorTipus.Homerseklet)
            {
                maxKilenges = 3.5m;
            }
            else if (szenzor.Tipus == SzenzorTipus.Talajnedvesseg)
            {
                maxKilenges = 9.0m;
            }
            else
            {
                maxKilenges = 1800.0m;
            }

            // [-1.0 ; +1.0] közötti véletlen szorzó generálása.
            decimal iranySzorzo = (decimal)(veletlen.NextDouble() * 2.0 - 1.0);
            decimal valtozas = iranySzorzo * maxKilenges;

            return Math.Round(szenzor.AktualisErtek + valtozas, 1);
        } // KovetkezoErtekSzamitasa

        // Egyetlen szenzor mérésének elvégzése, határérték-ellenőrzés és esemény kiváltása.
        private MeresiAdat MeresFuttatasaSzenzoron(Szenzor szenzor)
        {
            decimal ujErtek = KovetkezoErtekSzamitasa(szenzor);
            szenzor.ErtekFrissitese(ujErtek);

            bool tulAlacsony = szenzor.AktualisErtek < szenzor.MinKritikusHatar;
            bool tulMagas = szenzor.AktualisErtek > szenzor.MaxKritikusHatar;
            bool kritikusE = tulAlacsony || tulMagas;

            MeresiAdat adat = new MeresiAdat
            {
                SzenzorAzonosito = szenzor.Azonosito,
                Zona = szenzor.Zona,
                Tipus = szenzor.Tipus,
                Ertek = szenzor.AktualisErtek,
                Mertekegyseg = szenzor.Mertekegyseg,
                Idobelyeg = DateTime.Now,
                KritikusE = kritikusE
            };

            if (tulAlacsony)
            {
                string uzenet = $"ALACSONY HATÁRÉRTÉK ALATT ({szenzor.MinKritikusHatar} {szenzor.Mertekegyseg} alatt)! Beavatkozás javasolt.";
                KritikusErtekEsemeny?.Invoke(adat, uzenet);
            }
            else if (tulMagas)
            {
                string uzenet = $"MAGAS HATÁRÉRTÉK FELETT ({szenzor.MaxKritikusHatar} {szenzor.Mertekegyseg} felett)! Beavatkozás javasolt.";
                KritikusErtekEsemeny?.Invoke(adat, uzenet);
            }

            return adat;
        } // MeresFuttatasaSzenzoron

        // A teljes hálózat egy mérési körének végrehajtása.
        public List<MeresiAdat> MeresiKorFuttatasa()
        {
            List<MeresiAdat> korEredmenyek = new List<MeresiAdat>();

            foreach (Szenzor szenzor in szenzorok)
            {
                MeresiAdat eredmeny = MeresFuttatasaSzenzoron(szenzor);
                korEredmenyek.Add(eredmeny);
            } // foreach

            return korEredmenyek;
        } // MeresiKorFuttatasa

        // Egy konkrét szenzor azonnali mérése sztring azonosító alapján (létezésvizsgálat itt történik).
        public MeresiAdat EgyediSzenzorMerese(string azonosito)
        {
            MeresiAdat eredmeny = null;
            Szenzor keresett = SzenzorKeres(s => s.Azonosito.Equals(azonosito, StringComparison.OrdinalIgnoreCase));

            if (keresett != null)
            {
                eredmeny = MeresFuttatasaSzenzoron(keresett);
            }

            return eredmeny;
        } // EgyediSzenzorMerese

        // Matematikai segédfüggvény: az aktuális érték százalékos eltérése az ideális sáv közepétől.
        public decimal IdealistolValoElteresSzazalek(Szenzor szenzor)
        {
            decimal idealisKozep = (szenzor.MinKritikusHatar + szenzor.MaxKritikusHatar) / 2m;
            decimal elteres = 0m;

            if (idealisKozep != 0m)
            {
                elteres = Math.Round(Math.Abs(szenzor.AktualisErtek - idealisKozep) / idealisKozep * 100m, 1);
            }

            return elteres;
        } // IdealistolValoElteresSzazalek
    } // class SzimulaciosMotor
} // namespace
