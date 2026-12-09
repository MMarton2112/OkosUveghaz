// Készítette: Móricz Márton
// Feladat: Egy fizikai szenzor-csomópont adatmodellje, kritikus és fizikai határértékekkel,
//          valamint az aktuális mért érték biztonságos frissítésével.

using System;

namespace OkosUveghaz.Motor
{
    /// <summary>
    /// Egyetlen autonóm üvegházi szenzort reprezentáló osztály.
    /// A tulajdonságok kívülről csak olvashatók (private set), így az állapotát
    /// kizárólag ellenőrzött módon, az osztály metódusain keresztül lehet módosítani (egységbezárás).
    /// </summary>
    public class Szenzor
    {
        // A szenzor egyedi azonosítója (pl. "TEMP-01", "NEDV-01").
        public string Azonosito { get; private set; }

        // Az üvegház azon szekciója, ahol a szenzor elhelyezkedik (pl. "Paradicsom-zóna").
        public string Zona { get; private set; }

        // A mért fizikai mennyiség típusa (Hőmérséklet, Talajnedvesség vagy Fényerősség).
        public SzenzorTipus Tipus { get; private set; }

        // A kiíráshoz használt mértékegység (pl. "°C", "%", "lux").
        public string Mertekegyseg { get; private set; }

        // Kritikus alsó és felső határ: a növények számára még biztonságos sáv szélei.
        // Ha a mért érték ezen a tartományon kívül esik, a szimulációs motor riasztást vált ki.
        // A decimal típus pontos tizedes ábrázolást ad (nincs lebegőpontos kerekítési hiba).
        public decimal MinKritikusHatar { get; private set; }
        public decimal MaxKritikusHatar { get; private set; }

        // Fizikai mérési tartomány határai (pl. talajnedvesség nem lehet 0% alatt vagy 100% felett).
        // A szimulált értékeket mindig e két határ közé korlátozzuk.
        public decimal MinFizikaiErtek { get; private set; }
        public decimal MaxFizikaiErtek { get; private set; }

        // A szenzor legutóbb mért (vagy kezdeti) értéke; ebből indul ki a következő szimulációs lépés.
        public decimal AktualisErtek { get; private set; }

        /// <summary>
        /// Inicializálja a szenzor-csomópont minden adatát, kezdőértékét és határértékeit.
        /// </summary>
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

        /// <summary>
        /// Beállítja a szenzor új szimulált értékét úgy, hogy az biztosan a fizikai
        /// mérési határok [MinFizikaiErtek; MaxFizikaiErtek] között maradjon (clamping),
        /// és egy tizedesjegyre kerekíti.
        /// </summary>
        public void ErtekFrissitese(decimal ujErtek)
        {
            if (ujErtek < MinFizikaiErtek)
            {
                // Ha az új érték a fizikai minimum alá esne, a minimumra szorítjuk.
                AktualisErtek = MinFizikaiErtek;
            }
            else if (ujErtek > MaxFizikaiErtek)
            {
                // Ha az új érték a fizikai maximum fölé menne, a maximumra szorítjuk.
                AktualisErtek = MaxFizikaiErtek;
            }
            else
            {
                // Érvényes tartományon belül 1 tizedesjegy pontossággal rögzítjük.
                AktualisErtek = Math.Round(ujErtek, 1);
            }
        } // ErtekFrissitese
    } // class Szenzor
} // namespace
