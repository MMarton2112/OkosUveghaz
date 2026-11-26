// Készítette: Köllő Dorina
// Feladat: A gyűjtött mérési adatok JSON fájlba írása és visszaolvasása Newtonsoft.Json könyvtárral.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    public class JSONKezelo
    {
        // A mérési lista mentése behúzott, olvasható JSON fájlba.
        public string ExportalasJsonbe(List<MeresiAdat> adatok, string fajlnev = "uveghaz_adatok.json")
        {
            string teljesUtvonal = string.Empty;

            try
            {
                JsonSerializerSettings beallitasok = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };
                beallitasok.Converters.Add(new StringEnumConverter());

                string jsonTartalom = JsonConvert.SerializeObject(adatok, beallitasok);

                using (StreamWriter iro = new StreamWriter(fajlnev, false, Encoding.UTF8))
                {
                    iro.Write(jsonTartalom);
                    iro.Flush();
                }

                teljesUtvonal = Path.GetFullPath(fajlnev);
            }
            catch (DirectoryNotFoundException)
            {
                HibaKiirasa("Hiba: A célkönyvtár nem található a JSON mentésekor.");
            }
            catch (Exception ex)
            {
                HibaKiirasa($"Váratlan hiba a JSON írása során: {ex.Message}");
            }

            return teljesUtvonal;
        } // ExportalasJsonbe

        // A mentett JSON fájl visszaolvasása StreamReader és StringBuilder használatával.
        public List<MeresiAdat> BetoltesJsonbol(string fajlnev = "uveghaz_adatok.json")
        {
            List<MeresiAdat> eredmeny = new List<MeresiAdat>();

            try
            {
                StringBuilder sorok = new StringBuilder();

                using (StreamReader olvaso = new StreamReader(fajlnev, Encoding.UTF8))
                {
                    string sor;
                    while ((sor = olvaso.ReadLine()) != null)
                    {
                        sorok.AppendLine(sor);
                    } // while
                }

                List<MeresiAdat> beolvasott = JsonConvert.DeserializeObject<List<MeresiAdat>>(sorok.ToString());
                if (beolvasott != null)
                {
                    eredmeny = beolvasott;
                }
            }
            catch (FileNotFoundException)
            {
                HibaKiirasa($"Hiba: A(z) '{fajlnev}' fájl még nem létezik. Előbb exportáljon adatokat!");
            }
            catch (DirectoryNotFoundException)
            {
                HibaKiirasa("Hiba: A megadott könyvtár nem található.");
            }
            catch (Exception ex)
            {
                HibaKiirasa($"Váratlan hiba a JSON visszaolvasásakor: {ex.Message}");
            }

            return eredmeny;
        } // BetoltesJsonbol

        private void HibaKiirasa(string uzenet)
        {
            ConsoleColor eredetiSzin = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(uzenet);
            Console.ForegroundColor = eredetiSzin;
        } // HibaKiirasa
    } // class JsonKezelo
} // namespace
