// Készítette: Móricz Márton
// Feladat: A konzolalkalmazás belépési pontja, menürendszer, valamint a DLL, az adatbázis,
//          a Newtonsoft.Json kezelő és a LINQ elemző összekapcsolása.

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
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===================================================");
            Console.WriteLine("   OKOS ÜVEGHÁZ – SZENZORHÁLÓZAT SZIMULÁTOR");
            Console.WriteLine("===================================================");
            Console.ResetColor();

            SzimulaciosMotor motor = new SzimulaciosMotor();
            AdatbazisKezelo adatbazis = new AdatbazisKezelo();
            JsonKezelo jsonKezelo = new JsonKezelo();
            RiasztasNaplozo naplozo = new RiasztasNaplozo();
            AdatElemzo elemzo = new AdatElemzo();

            // Eseménykezelő feliratkoztatása a DLL eseményére.
            motor.KritikusErtekEsemeny += naplozo.RiasztasKezeles;

            // Szenzorhálózat feltöltése 3 üvegházi zónával.
            SzenzorokInicializalasa(motor);

            bool fut = true;
            while (fut)
            {
                MenuKiirasa();
                string valasztas = (Console.ReadLine() ?? string.Empty).Trim();

                if (valasztas == "1")
                {
                    SzimulacioFuttatasa(motor, adatbazis);
                }
                else if (valasztas == "2")
                {
                    EgyediMeresFuttatasa(motor, adatbazis);
                }
                else if (valasztas == "3")
                {
                    List<MeresiAdat> osszesAdat = adatbazis.OsszesMeresLekerdezese();
                    //elemzo.StatisztikakKiirasa(osszesAdat);
                }
                else if (valasztas == "4")
                {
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
                    List<MeresiAdat> visszaolvasott = jsonKezelo.BetoltesJsonbol();
                    if (visszaolvasott.Count > 0)
                    {
                        Console.WriteLine($"Sikeres JSON visszaolvasás: {visszaolvasott.Count} db rekord található a fájlban.");
                    }
                }
                else if (valasztas == "6")
                {
                    SzenzorAllapotokKiirasa(motor);
                }
                else if (valasztas == "0")
                {
                    fut = false;
                }
                else
                {
                    Console.WriteLine("Érvénytelen menüpont! Kérem, 0 és 6 közötti számot adjon meg.");
                }
            } // while

            Console.WriteLine("\nNyomjon meg egy billentyűt a kilépéshez!");
            Console.ReadKey(true);
        } // Main

        private static void SzenzorokInicializalasa(SzimulaciosMotor motor)
        {
            motor.SzenzorHozzaadas(new Szenzor("TEMP-01", "Paradicsom-zóna", SzenzorTipus.Homerseklet, "°C", 24.0m, 15.0m, 32.0m, 0.0m, 50.0m));
            motor.SzenzorHozzaadas(new Szenzor("NEDV-01", "Paradicsom-zóna", SzenzorTipus.Talajnedvesseg, "%", 55.0m, 30.0m, 80.0m, 0.0m, 100.0m));
            motor.SzenzorHozzaadas(new Szenzor("TEMP-02", "Paprika-zóna", SzenzorTipus.Homerseklet, "°C", 26.0m, 18.0m, 34.0m, 0.0m, 50.0m));
            motor.SzenzorHozzaadas(new Szenzor("NEDV-02", "Paprika-zóna", SzenzorTipus.Talajnedvesseg, "%", 48.0m, 35.0m, 75.0m, 0.0m, 100.0m));
            motor.SzenzorHozzaadas(new Szenzor("FENY-01", "Palántanevelő", SzenzorTipus.Fenyerosseg, "lux", 8500.0m, 3000.0m, 15000.0m, 0.0m, 25000.0m));
            motor.SzenzorHozzaadas(new Szenzor("TEMP-03", "Palántanevelő", SzenzorTipus.Homerseklet, "°C", 22.0m, 16.0m, 28.0m, 0.0m, 50.0m));
        } // SzenzorokInicializalasa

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

        private static void SzimulacioFuttatasa(SzimulaciosMotor motor, AdatbazisKezelo adatbazis)
        {
            Console.Write("Hány mérési kört szeretne futtatni (1–20)? ");
            string bemenet = Console.ReadLine() ?? string.Empty;

            if (int.TryParse(bemenet, out int korokSzama) && korokSzama >= 1 && korokSzama <= 20)
            {
                int mentettDb = 0;

                for (int kor = 1; kor <= korokSzama; kor++)
                {
                    Console.WriteLine($"\n--- {kor}. mérési kör ---");
                    List<MeresiAdat> eredmenyek = motor.MeresiKorFuttatasa();

                    foreach (MeresiAdat adat in eredmenyek)
                    {
                        adatbazis.MeresMentese(adat);
                        mentettDb++;

                        string allapot = adat.KritikusE ? "KRITIKUS" : "Rendben";
                        Console.ForegroundColor = adat.KritikusE ? ConsoleColor.Yellow : ConsoleColor.Gray;
                        Console.WriteLine(
                            $"  {adat.SzenzorAzonosito,-8} | {adat.Zona,-16} | " +
                            $"{adat.Ertek,7} {adat.Mertekegyseg,-4} | Állapot: {allapot}");
                        Console.ResetColor();
                    } // foreach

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

        private static void EgyediMeresFuttatasa(SzimulaciosMotor motor, AdatbazisKezelo adatbazis)
        {
            Console.Write("Adja meg a mérendő szenzor azonosítóját (pl. TEMP-01): ");
            string azonosito = (Console.ReadLine() ?? string.Empty).Trim();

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


