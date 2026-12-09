// Készítette: Móricz Márton
// Feladat: A szenzorhálózat központi szimulációs és matematikai logikája (DLL).
//          Tartalmazza a saját delegáltat, a beépített Func delegáltat, a kritikus
//          riasztási eseményt és a mérési algoritmusokat.

using System;
using System.Collections.Generic;

namespace OkosUveghaz.Motor
{
    /// <summary>
    /// Saját delegált (függvénymutató) típus a kritikus mérési riasztások továbbításához.
    /// Meghatározza a szerződést: minden feliratkozó eseménykezelő metódusnak
    /// pontosan egy MeresiAdat és egy string paramétert kell fogadnia, visszatérési értéke pedig void.
    /// </summary>
    public delegate void RiasztasKezeloDelegalt(MeresiAdat adat, string uzenet);

    /// <summary>
    /// A szenzorhálózat működését irányító szimulációs motor.
    /// Külön DLL-ben kap helyet, így teljesen független a konzolos felülettől és az adatbázistól.
    /// </summary>
    public class SzimulaciosMotor
    {
        // A hálózatban regisztrált szenzorok belső listája.
        private readonly List<Szenzor> szenzorok = new List<Szenzor>();

        // Egyetlen közös véletlenszám-generátor példány a teljes motorhoz
        // (így gyors egymásutánban hívva sem generál azonos időalapú seed-del egyforma számokat).
        private readonly Random veletlen = new Random();

        /// <summary>
        /// Esemény, amely akkor váltódik ki, ha egy szenzor értéke kilép a biztonságos tartományból.
        /// Az event kulcsszó biztosítja, hogy külső osztályok csak feliratkozni (+=) és leiratkozni (-=)
        /// tudjanak rá, közvetlenül elsütni vagy felülírni nem (Kiadó–Feliratkozó minta).
        /// </summary>
        public event RiasztasKezeloDelegalt KritikusErtekEsemeny;

        /// <summary>
        /// Csak olvasható nézet a regisztrált szenzorok listájáról.
        /// Kívülről bejárható (foreach), de közvetlenül nem adható hozzá és nem törölhető belőle elem.
        /// </summary>
        public IReadOnlyList<Szenzor> Szenzorok
        {
            get { return szenzorok.AsReadOnly(); }
        }

        /// <summary>
        /// Új szenzor-csomópont regisztrálása a hálózatba (null érték figyelmen kívül hagyásával).
        /// </summary>
        public void SzenzorHozzaadas(Szenzor ujSzenzor)
        {
            if (ujSzenzor != null)
            {
                szenzorok.Add(ujSzenzor);
            }
        } // SzenzorHozzaadas

        /// <summary>
        /// Strukturált lineáris keresés beépített Func&lt;Szenzor, bool&gt; delegálttal.
        /// A feltetel paraméter egy tetszőleges keresési szabályt (pl. lambda-kifejezést) vár,
        /// amely egy Szenzor objektumra igaz vagy hamis értéket ad vissza.
        /// A while ciklus addig fut, amíg a lista végére nem érünk vagy meg nem találjuk az első egyezést
        /// (egyetlen kilépési pont, korai return nélkül).
        /// </summary>
        public Szenzor SzenzorKeres(Func<Szenzor, bool> feltetel)
        {
            Szenzor talalat = null;

            if (feltetel != null)
            {
                int index = 0;

                while (index < szenzorok.Count && talalat == null)
                {
                    if (feltetel(szenzorok[index]))
                    {
                        talalat = szenzorok[index];
                    }
                    index++;
                } // while
            }

            return talalat;
        } // SzenzorKeres

        /// <summary>
        /// Matematikai szimulációs modell: véletlen bolyongás (Random Walk).
        /// Nem teljesen véletlen számot húz a semmiből, hanem a szenzor előző értékéhez képest
        /// lép el pozitív vagy negatív irányba egy típustól függő maximális kilengésen belül.
        /// Így az idősor valósághűen, fokozatosan változik.
        /// </summary>
        public decimal KovetkezoErtekSzamitasa(Szenzor szenzor)
        {
            // Szenzortípusonként eltérő maximális lépésköz egyetlen mérési körben.
            // A switch szerkezet átlátható, és új szenzortípus felvételekor biztonságosan bővíthető.
            decimal maxKilenges;

            switch (szenzor.Tipus)
            {
                case SzenzorTipus.Homerseklet:
                    maxKilenges = 3.5m;     // legfeljebb ±3,5 °C változás körönként
                    break;
                case SzenzorTipus.Talajnedvesseg:
                    maxKilenges = 9.0m;     // legfeljebb ±9,0 % változás körönként
                    break;
                case SzenzorTipus.Fenyerosseg:
                    maxKilenges = 1800.0m;  // legfeljebb ±1800 lux változás körönként
                    break;
                default:
                    maxKilenges = 1.0m;     // biztonsági alapérték ismeretlen típus esetén
                    break;
            } // switch

            // A NextDouble() [0.0 ; 1.0) közötti számot ad -> * 2.0 - 1.0 átalakítással [-1.0 ; +1.0) lesz.
            // Ez határozza meg a változás irányát (csökkenés vagy növekedés) és arányát.
            decimal iranySzorzo = (decimal)(veletlen.NextDouble() * 2.0 - 1.0);
            decimal valtozas = iranySzorzo * maxKilenges;

            // Az új értéket 1 tizedesjegyre kerekítve adjuk vissza.
            return Math.Round(szenzor.AktualisErtek + valtozas, 1);
        } // KovetkezoErtekSzamitasa

        /// <summary>
        /// Egyetlen szenzor mérésének teljes folyamata: új érték kiszámítása, fizikai korlátozás,
        /// kritikus határérték-ellenőrzés, mérési rekord (DTO) összeállítása és szükség esetén
        /// a riasztási esemény kiváltása.
        /// </summary>
        private MeresiAdat MeresFuttatasaSzenzoron(Szenzor szenzor)
        {
            // 1. Új érték generálása véletlen bolyongással, majd fizikai határok közé szorítása.
            decimal ujErtek = KovetkezoErtekSzamitasa(szenzor);
            szenzor.ErtekFrissitese(ujErtek);

            // 2. Annak ellenőrzése, hogy a frissített érték kilépett-e a növénynek biztonságos sávból.
            bool tulAlacsony = szenzor.AktualisErtek < szenzor.MinKritikusHatar;
            bool tulMagas = szenzor.AktualisErtek > szenzor.MaxKritikusHatar;
            bool kritikusE = tulAlacsony || tulMagas;

            // 3. Mérési adatobjektum (DTO) létrehozása az aktuális időbélyeggel.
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

            // 4. Esemény kiváltása kritikus esetben.
            // A "?." (null-feltételes operátor) biztosítja, hogy ha egyetlen osztály sincs
            // feliratkozva az eseményre, akkor ne keletkezzen NullReferenceException.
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

        /// <summary>
        /// A hálózat összes regisztrált szenzorán végrehajt egy-egy mérést,
        /// és listában visszaadja a kör során keletkezett mérési rekordokat.
        /// Megjegyzés: az esetleges riasztási események már a ciklus futása közben, szinkron módon lefutnak.
        /// </summary>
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

        /// <summary>
        /// Egy konkrét szenzor azonnali mérése az azonosítója alapján.
        /// A keresést a Func delegáltat használó SzenzorKeres metódussal, lambda-kifejezéssel végzi,
        /// kis- és nagybetűktől függetlenül (OrdinalIgnoreCase). Ha nincs találat, null értéket ad vissza.
        /// </summary>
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

        /// <summary>
        /// Matematikai segédfüggvény: kiszámítja, hogy a szenzor aktuális értéke hány százalékkal
        /// tér el az ideális (biztonságos) sáv számtani közepétől.
        /// Képlet: |aktuális - ideálisKözép| / |ideálisKözép| * 100.
        /// </summary>
        public decimal IdealistolValoElteresSzazalek(Szenzor szenzor)
        {
            decimal idealisKozep = (szenzor.MinKritikusHatar + szenzor.MaxKritikusHatar) / 2m;
            decimal elteres = 0m;

            // Nullával való osztás elleni védelem.
            if (idealisKozep != 0m)
            {
                elteres = Math.Round(Math.Abs(szenzor.AktualisErtek - idealisKozep) / Math.Abs(idealisKozep) * 100m, 1);
            }

            return elteres;
        } // IdealistolValoElteresSzazalek
    } // class SzimulaciosMotor
} // namespace
