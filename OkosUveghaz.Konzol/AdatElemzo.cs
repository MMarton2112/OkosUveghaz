// Készítette: Köllő Dorina
// Feladat: A gyűjtött mérési adatok statisztikai elemzése 4 különböző LINQ lekérdezéssel.

using System;
using System.Collections.Generic;
using System.Linq;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    public class AdatElemzo
    {
        public void StatisztikakKiirasa(List<MeresiAdat> adatok)
        {
            if (adatok.Count == 0)
            {
                Console.WriteLine("Még nincs elemzésre alkalmas mérési adat az adatbázisban.");
            }
            else
            {
                Console.WriteLine("\n================ LINQ STATISZTIKÁK ================");

                // 1. LINQ lekérdezés: Szenzortípusonkénti átlag, minimum és maximum értékek.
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

                // 2. LINQ lekérdezés: Az 5 legutóbbi kritikus mérés listázása.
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

                // 3. LINQ lekérdezés: Zónák rangsora a kritikus riasztások száma alapján.
                Console.WriteLine("\n3. Zónák rangsora a kritikus riasztások száma alapján:");
                var zonaRangsor = adatok
                    .GroupBy(m => m.Zona)
                    .Select(csoport => new
                    {
                        Zona = csoport.Key,
                        OsszesMeres = csoport.Count(),
                        KritikusDb = csoport.Count(x => x.KritikusE)
                    })
                    .OrderByDescending(z => z.KritikusDb);

                foreach (var z in zonaRangsor)
                {
                    Console.WriteLine($"  - {z.Zona}: {z.KritikusDb} kritikus / {z.OsszesMeres} összes mérés");
                } // foreach

                // 4. LINQ lekérdezés: A legmagasabb mért hőmérséklet megkeresése.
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
