// Készítette: Móricz Márton
// Feladat: A konzolalkalmazás belépési pontja, interaktív 0–6 főmenü, valamint a DLL
//          (OkosUveghaz.Motor), az SQLite adatbázis, a Newtonsoft.Json kezelő,
//          a riasztásnaplózó és a LINQ elemző összekapcsolása.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // UTF-8 kimeneti kódolás beállítása, hogy a magyar ékezetek és a "°C" jel is helyesen jelenjen meg.
            Console.OutputEncoding = Encoding.UTF8;

            // A rendszer fő rétegeinek / komponenseinek példányosítása:
            // - motor: a külön DLL-ben lévő szimulációs és matematikai logika
            // - adatbazis: helyi SQLite adattároló (automatikusan létrehozza az uveghaz_meresek.db fájlt)
            // - jsonKezelo: JSON exportáló és visszaolvasó
            // - naplozo: a kritikus riasztási események kezelője
            // - elemzo: a 4 db LINQ lekérdezést futtató statisztikai osztály
            SzimulaciosMotor motor = new SzimulaciosMotor();
            AdatbazisKezelo adatbazis = new AdatbazisKezelo();
            JsonKezelo jsonKezelo = new JsonKezelo();
            RiasztasNaplozo naplozo = new RiasztasNaplozo();
            AdatElemzo elemzo = new AdatElemzo();

            // Eseménykezelő feliratkoztatása (+=) a DLL KritikusErtekEsemeny eseményére.
            // Így laza csatolást érünk el: a DLL nem ismeri a konzolt, csak kiváltja az eseményt,
            // a RiasztasNaplozo pedig elkapja és pirossal kiírja.
            motor.KritikusErtekEsemeny += naplozo.RiasztasKezeles;

            // A szimulált üvegházi szenzorhálózat feltöltése 3 zóna összesen 6 szenzorával.
            SzenzorokInicializalasa(motor);

            // Főmenü vezérlő ciklus: minden kör elején törli a konzolt és frissen rajzolja ki a menüt,
            // így a felület áttekinthető marad, és nem görget a végtelenségig.
            bool fut = true;
            while (fut)
            {
                KepernyoTorlesEsFejlec();
                MenuKiirasa();

                // A null-összevonó operátor (??) megvéd attól, ha a ReadLine null-t adna vissza,
                // a Trim() pedig eltávolítja a véletlen szóközöket a bemenet elejéről/végéről.
                string valasztas = (Console.ReadLine() ?? string.Empty).Trim();

                if (valasztas == "1")
                {
                    // Több szimulációs kör futtatása és a mérések mentése SQLite adatbázisba.
                    KepernyoTorlesEsFejlec();
                    Console.WriteLine();
                    SzimulacioFuttatasa(motor, adatbazis);
                }
                else if (valasztas == "2")
                {
                    // Egy kiválasztott szenzor azonnali mérése azonosító alapján (Func delegáltas kereséssel).
                    KepernyoTorlesEsFejlec();
                    Console.WriteLine();
                    EgyediMeresFuttatasa(motor, adatbazis);
                }
                else if (valasztas == "3")
                {
                    // Összes rögzített mérés beolvasása SQLite-ból és a 4 LINQ lekérdezés lefuttatása.
                    KepernyoTorlesEsFejlec();
                    List<MeresiAdat> osszesAdat = adatbazis.OsszesMeresLekerdezese();
                    elemzo.StatisztikakKiirasa(osszesAdat);
                }
                else if (valasztas == "4")
                {
                    // Adatbázisban tárolt mérések exportálása formázott JSON fájlba.
                    KepernyoTorlesEsFejlec();
                    Console.WriteLine();
                    List<MeresiAdat> osszesAdat = adatbazis.OsszesMeresLekerdezese();
                    if (osszesAdat.Count == 0)
                    {
                        Console.WriteLine("Nincs exportálható adat. Előbb futtasson legalább egy szimulációt!");
                    }
                    else
                    {
                        string utvonal = jsonKezelo.ExportalasJsonbe(osszesAdat);
                        if (!string.IsNullOrEmpty(utvonal))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"Sikeres JSON export ({osszesAdat.Count} rekord mentve): {utvonal}");
                            Console.ResetColor();
                        }
                    }
                }
                else if (valasztas == "5")
                {
                    // A korábban kiírt JSON fájl visszaolvasása és a deszerializált rekordszám ellenőrzése.
                    KepernyoTorlesEsFejlec();
                    Console.WriteLine();
                    List<MeresiAdat> visszaolvasott = jsonKezelo.BetoltesJsonbol();
                    if (visszaolvasott.Count > 0)
                    {
                        Console.WriteLine($"Sikeres JSON visszaolvasás: {visszaolvasott.Count} db rekord található a fájlban.");
                    }
                }
                else if (valasztas == "6")
                {
                    // A 6 regisztrált szenzor pillanatnyi értékének és ideálistól való eltérésének listázása.
                    KepernyoTorlesEsFejlec();
                    SzenzorAllapotokKiirasa(motor);
                }
                else if (valasztas == "0")
                {
                    // Kilépés a főciklusból.
                    fut = false;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nÉrvénytelen menüpont! Kérem, 0 és 6 közötti számot adjon meg.");
                    Console.ResetColor();
                }

                // Ha nem kilépést választott a felhasználó, megvárjuk, amíg elolvassa az eredményt,
                // mielőtt a következő cikluslépés letörli a képernyőt és újra kirajzolja a főmenüt.
                if (fut)
                {
                    VisszateresFomenube();
                }
            } // while

            Console.WriteLine("\nViszontlátásra! Nyomjon meg egy billentyűt a kilépéshez!");
            // A true paraméter megakadályozza, hogy a lenyomott billentyű kiíródjon a konzolra.
            Console.ReadKey(true);
        } // Main

        /// <summary>
        /// Törli a konzolképernyőt (Console.Clear) és kirajzolja az alkalmazás zöld fejlécét,
        /// hogy minden menüpont áttekinthető, tiszta felületen jelenjen meg.
        /// </summary>
        private static void KepernyoTorlesEsFejlec()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===================================================");
            Console.WriteLine("   OKOS ÜVEGHÁZ – SZENZORHÁLÓZAT SZIMULÁTOR");
            Console.WriteLine("===================================================");
            Console.ResetColor();
        } // KepernyoTorlesEsFejlec

        /// <summary>
        /// Megállítja a programot egy billentyűleütésig, hogy a felhasználó kényelmesen elolvashassa
        /// a kiírt eredményeket, mielőtt visszatér a letisztított főmenübe.
        /// </summary>
        private static void VisszateresFomenube()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nNyomjon meg egy billentyűt a főmenübe való visszatéréshez...");
            Console.ResetColor();
            Console.ReadKey(true);
        } // VisszateresFomenube

        /// <summary>
        /// Feltölti a szimulációs motort 3 üvegházi zóna (Paradicsom, Paprika, Palántanevelő)
        /// összesen 6 szenzorával.
        /// Konstruktor paraméterek sorrendje:
        /// (azonosító, zóna, típus, mértékegység, kezdőérték, minKritikus, maxKritikus, minFizikai, maxFizikai)
        /// </summary>
        private static void SzenzorokInicializalasa(SzimulaciosMotor motor)
        {
            motor.SzenzorHozzaadas(new Szenzor("TEMP-01", "Paradicsom-zóna", SzenzorTipus.Homerseklet, "°C", 24.0m, 15.0m, 32.0m, 0.0m, 50.0m));
            motor.SzenzorHozzaadas(new Szenzor("NEDV-01", "Paradicsom-zóna", SzenzorTipus.Talajnedvesseg, "%", 55.0m, 30.0m, 80.0m, 0.0m, 100.0m));
            motor.SzenzorHozzaadas(new Szenzor("TEMP-02", "Paprika-zóna", SzenzorTipus.Homerseklet, "°C", 26.0m, 18.0m, 34.0m, 0.0m, 50.0m));
            motor.SzenzorHozzaadas(new Szenzor("NEDV-02", "Paprika-zóna", SzenzorTipus.Talajnedvesseg, "%", 48.0m, 35.0m, 75.0m, 0.0m, 100.0m));
            motor.SzenzorHozzaadas(new Szenzor("FENY-01", "Palántanevelő", SzenzorTipus.Fenyerosseg, "lux", 8500.0m, 3000.0m, 15000.0m, 0.0m, 25000.0m));
            motor.SzenzorHozzaadas(new Szenzor("TEMP-03", "Palántanevelő", SzenzorTipus.Homerseklet, "°C", 22.0m, 16.0m, 28.0m, 0.0m, 50.0m));
        } // SzenzorokInicializalasa

        /// <summary>
        /// Kiírja a konzolra a választható 0–6 menüpontokat.
        /// </summary>
        private static void MenuKiirasa()
        {
            Console.WriteLine("\n------------------- FŐMENÜ -------------------");
            Console.WriteLine("1 - Szimulációs körök futtatása és mentés adatbázisba");
            Console.WriteLine("2 - Egy konkrét szenzor azonnali mérése (azonosító alapján)");
            Console.WriteLine("3 - Statisztikák megtekintése (LINQ lekérdezések)");
            Console.WriteLine("4 - Összes mérés exportálása JSON fájlba");
            Console.WriteLine("5 - Mentett JSON fájl visszaolvasása és ellenőrzése");
            Console.WriteLine("6 - Aktuális szenzorhálózat állapotának listázása");
            Console.WriteLine("0 - Kilépés");
            Console.Write("Választás: ");
        } // MenuKiirasa

        /// <summary>
        /// Bekéri a futtatandó körök számát (1–20), lefuttatja a szimulációt a DLL motorral,
        /// elmenti a méréseket az SQLite adatbázisba, és színekkel jelölve kiírja az eredményeket.
        /// </summary>
        private static void SzimulacioFuttatasa(SzimulaciosMotor motor, AdatbazisKezelo adatbazis)
        {
            Console.Write("Hány mérési kört szeretne futtatni (1–20)? ");
            string bemenet = Console.ReadLine() ?? string.Empty;

            // Az int.TryParse biztonságosan ellenőrzi, hogy érvényes egész számot adott-e meg a felhasználó
            // (hibás szövegre nem dob kivételt, csak false értéket ad vissza).
            if (int.TryParse(bemenet, out int korokSzama) && korokSzama >= 1 && korokSzama <= 20)
            {
                int mentettDb = 0;

                for (int kor = 1; kor <= korokSzama; kor++)
                {
                    Console.WriteLine($"\n--- {kor}. mérési kör ---");

                    // A MeresiKorFuttatasa végigmegy a 6 szenzoron; ha valamelyik kritikus értéket ad,
                    // a piros [RIASZTÁS] üzenet már e hívás közben, szinkron módon megjelenik a konzolon.
                    List<MeresiAdat> eredmenyek = motor.MeresiKorFuttatasa();

                    foreach (MeresiAdat adat in eredmenyek)
                    {
                        adatbazis.MeresMentese(adat);
                        mentettDb++;

                        // A kritikus méréseket sárgával, a normálisakat szürkével emeljük ki.
                        // A formázók (pl. -8, 7) fix szélességű, táblázatos oszlopigazítást adnak.
                        string allapot = adat.KritikusE ? "KRITIKUS" : "Rendben";
                        Console.ForegroundColor = adat.KritikusE ? ConsoleColor.Yellow : ConsoleColor.Gray;
                        Console.WriteLine(
                            $"  {adat.SzenzorAzonosito,-8} | {adat.Zona,-16} | " +
                            $"{adat.Ertek,7} {adat.Mertekegyseg,-4} | Állapot: {allapot}");
                        Console.ResetColor();
                    } // foreach

                    // Rövid (250 ms) szünet a körök között a vizuális követhetőségért és az eltérő időbélyegekért.
                    Thread.Sleep(250);
                } // for

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nSikeres szimuláció: összesen {mentettDb} mérés mentve az SQLite adatbázisba.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Hiba: Kérem, 1 és 20 közötti egész számot adjon meg!");
            }
        } // SzimulacioFuttatasa

        /// <summary>
        /// Egyetlen szenzor célzott mérése a felhasználó által beírt azonosító alapján.
        /// Ha a motor megtalálja a szenzort, a mérést az adatbázisba is elmenti.
        /// </summary>
        private static void EgyediMeresFuttatasa(SzimulaciosMotor motor, AdatbazisKezelo adatbazis)
        {
            Console.Write("Adja meg a mérendő szenzor azonosítóját (pl. TEMP-01): ");
            string azonosito = (Console.ReadLine() ?? string.Empty).Trim();

            // A motor belső Func delegáltas kereséssel megkeresi és megméri a szenzort.
            MeresiAdat eredmeny = motor.EgyediSzenzorMerese(azonosito);

            if (eredmeny == null)
            {
                Console.WriteLine($"Hiba: Nem található '{azonosito}' azonosítójú szenzor a hálózatban.");
            }
            else
            {
                adatbazis.MeresMentese(eredmeny);
                Console.WriteLine(
                    $"Sikeres mérés és mentés: {eredmeny.SzenzorAzonosito} ({eredmeny.Zona}) -> " +
                    $"{eredmeny.Ertek} {eredmeny.Mertekegyseg} [{eredmeny.Idobelyeg:HH:mm:ss}]");
            }
        } // EgyediMeresFuttatasa

        /// <summary>
        /// Kilistázza a hálózat összes regisztrált szenzorának aktuális értékét,
        /// valamint a DLL matematikai segédfüggvényével kiszámított százalékos eltérését az ideális középértéktől.
        /// </summary>
        private static void SzenzorAllapotokKiirasa(SzimulaciosMotor motor)
        {
            Console.WriteLine("\n--- Regisztrált szenzorok aktuális állapota ---");
            foreach (Szenzor s in motor.Szenzorok)
            {
                decimal elteres = motor.IdealistolValoElteresSzazalek(s);
                Console.WriteLine(
                    $"  {s.Azonosito,-8} | {s.Zona,-16} | {s.Tipus,-15} | " +
                    $"Aktuális: {s.AktualisErtek,7} {s.Mertekegyseg,-4} | " +
                    $"Ideálistól való eltérés: {elteres,5}%");
            } // foreach
        } // SzenzorAllapotokKiirasa
    } // class Program
} // namespace
