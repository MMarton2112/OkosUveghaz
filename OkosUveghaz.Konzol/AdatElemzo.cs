// Készítette: Köllő Dorina
// Feladat: A gyűjtött mérési adatok statisztikai elemzése 4 különböző LINQ lekérdezéssel
//          (Method Syntax / láncolt lambda-kifejezésekkel).

using System;
using System.Collections.Generic;
using System.Linq;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    /// <summary>
    /// Az adatbázisból visszatöltött mérési rekordokon futtatott LINQ elemzéseket összefogó osztály.
    /// </summary>
    public class AdatElemzo
    {
        /// <summary>
        /// Lefuttatja mind a 4 LINQ lekérdezést a kapott mérési listán, és áttekinthetően kiírja a konzolra.
        /// </summary>
        public void StatisztikakKiirasa(List<MeresiAdat> adatok)
        {
            // Üres vagy null lista esetén nem futtatunk aggregációt (pl. Average/Min/Max kivételt dobna üres kollekcióra).
            if (adatok == null || adatok.Count == 0)
            {
                Console.WriteLine("Még nincs elemzésre alkalmas mérési adat az adatbázisban.");
            }
            else
            {
                Console.WriteLine("\n================ LINQ STATISZTIKÁK ================");

                // -----------------------------------------------------------------
                // 1. LINQ lekérdezés: Szenzortípusonkénti darabszám, átlag, min és max.
                // - GroupBy: összetett névtelen kulcs alapján (Tipus + Mertekegyseg) csoportosítjuk a méréseket,
                //            így a csoport kulcsából a mértékegység is közvetlenül kiolvasható.
                // - Select: minden csoportból egy új névtelen objektumba kiszámoljuk az aggregált statisztikákat
                //           (Count, Average 2 tizedesjegyre kerekítve, Min, Max).
                // -----------------------------------------------------------------
                Console.WriteLine("\n1. Szenzortípusonkénti összesítés:");
                var tipusStatisztika = adatok
                    .GroupBy(m => new { m.Tipus, m.Mertekegyseg })
                    .Select(csoport => new
                    {
                        Tipus = csoport.Key.Tipus,
                        Mertekegyseg = csoport.Key.Mertekegyseg,
                        Darabszam = csoport.Count(),
                        Atlag = Math.Round(csoport.Average(x => x.Ertek), 2),
                        Minimum = csoport.Min(x => x.Ertek),
                        Maximum = csoport.Max(x => x.Ertek)
                    });

                foreach (var sor in tipusStatisztika)
                {
                    Console.WriteLine(
                        $"  - {sor.Tipus}: {sor.Darabszam} db mérés | " +
                        $"Átlag: {sor.Atlag} {sor.Mertekegyseg} | " +
                        $"Min: {sor.Minimum} | Max: {sor.Maximum}");
                } // foreach

                // -----------------------------------------------------------------
                // 2. LINQ lekérdezés: Az 5 legutóbbi kritikus mérés listázása.
                // - Where: csak a kritikus határértéket átlépő rekordokat tartjuk meg (KritikusE == true).
                // - OrderByDescending: időbélyeg szerint csökkenő sorrendbe rendezzük (legfrissebb elöl).
                // - Take(5): legfeljebb az első 5 elemet vesszük ki.
                // - ToList(): azonnal kiértékeli a lekérdezést listába, így a .Count és a foreach
                //             nem futtatja le kétszer (elkerülve a többszöri kiértékelést).
                // -----------------------------------------------------------------
                Console.WriteLine("\n2. Legutóbbi kritikus mérések (max. 5 db):");
                var kritikusMeresek = adatok
                    .Where(m => m.KritikusE)
                    .OrderByDescending(m => m.Idobelyeg)
                    .Take(5)
                    .ToList();

                if (kritikusMeresek.Count == 0)
                {
                    Console.WriteLine("  Nem történt kritikus határérték-átlépés.");
                }
                else
                {
                    foreach (MeresiAdat m in kritikusMeresek)
                    {
                        Console.WriteLine(
                            $"  - [{m.Idobelyeg:yyyy-MM-dd HH:mm:ss}] {m.Zona} ({m.SzenzorAzonosito}): " +
                            $"{m.Ertek} {m.Mertekegyseg}");
                    } // foreach
                }

                // -----------------------------------------------------------------
                // 3. LINQ lekérdezés: Zónák rangsora a kritikus riasztások száma alapján.
                // - GroupBy: üvegházi zóna neve szerint csoportosítjuk az összes mérést.
                // - Select: zónánként megszámoljuk az összes mérést és a feltételes Count(x => x.KritikusE)
                //           hívással a kritikus mérések darabszámát.
                // - OrderByDescending + ThenBy: legtöbb riasztástól a legkevesebbig rendezünk,
                //                               egyenlőség esetén zónanév szerint ABC-sorrendben.
                // -----------------------------------------------------------------
                Console.WriteLine("\n3. Zónák rangsora a kritikus riasztások száma alapján:");
                var zonaRangsor = adatok
                    .GroupBy(m => m.Zona)
                    .Select(csoport => new
                    {
                        Zona = csoport.Key,
                        OsszesMeres = csoport.Count(),
                        KritikusDb = csoport.Count(x => x.KritikusE)
                    })
                    .OrderByDescending(z => z.KritikusDb)
                    .ThenBy(z => z.Zona);

                foreach (var z in zonaRangsor)
                {
                    Console.WriteLine($"  - {z.Zona}: {z.KritikusDb} kritikus / {z.OsszesMeres} összes mérés");
                } // foreach

                // -----------------------------------------------------------------
                // 4. LINQ lekérdezés: A teljes időszak legmagasabb mért hőmérséklete.
                // - Where: kiszűrjük kizárólag a Homerseklet típusú szenzorok méréseit.
                // - OrderByDescending: érték szerint csökkenő sorrendbe rendezzük.
                // - FirstOrDefault(): visszaadja az első (legnagyobb) elemet, vagy null-t, ha nincs
                //                     hőmérsékleti mérés (biztonságosabb a First()-nél, mert nem dob kivételt).
                // -----------------------------------------------------------------
                Console.WriteLine("\n4. Legmagasabb mért hőmérséklet a teljes időszakban:");
                MeresiAdat legmelegebb = adatok
                    .Where(m => m.Tipus == SzenzorTipus.Homerseklet)
                    .OrderByDescending(m => m.Ertek)
                    .FirstOrDefault();

                if (legmelegebb != null)
                {
                    Console.WriteLine(
                        $"  - {legmelegebb.Ertek} {legmelegebb.Mertekegyseg} | " +
                        $"Zóna: {legmelegebb.Zona} ({legmelegebb.SzenzorAzonosito}) | " +
                        $"Időpont: {legmelegebb.Idobelyeg:yyyy-MM-dd HH:mm:ss}");
                }
                else
                {
                    Console.WriteLine("  Nincs hőmérsékleti mérés az adatok között.");
                }
            }
        } // StatisztikakKiirasa
    } // class AdatElemzo
} // namespace
