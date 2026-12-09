// Készítette: Köllő Dorina
// Feladat: A gyűjtött mérési adatok JSON fájlba írása (szerializálás) és visszaolvasása
//          (deszerializálás) Newtonsoft.Json könyvtárral, strukturált hibakezeléssel.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    /// <summary>
    /// A mérési adatok JSON formátumú exportálásáért és visszaolvasásáért felelős osztály.
    /// </summary>
    public class JsonKezelo
    {
        /// <summary>
        /// A kapott mérési listát ember által jól olvasható, behúzott JSON fájlba menti,
        /// és siker esetén visszaadja a mentett fájl teljes elérési útvonalát.
        /// </summary>
        public string ExportalasJsonbe(List<MeresiAdat> adatok, string fajlnev = "uveghaz_adatok.json")
        {
            string teljesUtvonal = string.Empty;

            try
            {
                // Szerializációs beállítások:
                // - Formatting.Indented: szép, többsoros, behúzott JSON kimenet.
                // - StringEnumConverter: az enum értékeket szövegként (pl. "Homerseklet") írja ki,
                //                        nem számkódként (0, 1, 2).
                JsonSerializerSettings beallitasok = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };
                beallitasok.Converters.Add(new StringEnumConverter());

                // C# objektumlista átalakítása JSON szöveggé.
                string jsonTartalom = JsonConvert.SerializeObject(adatok, beallitasok);

                // Fájlba írás UTF-8 kódolással (magyar ékezetek és °C megőrzése).
                // A második paraméter (false) azt jelzi, hogy felülírjuk a korábbi exportot (nem hozzáfűzzük).
                // A using blokk biztosítja a fájlfolyam automatikus lezárását.
                using (StreamWriter iro = new StreamWriter(fajlnev, false, Encoding.UTF8))
                {
                    iro.Write(jsonTartalom);
                    iro.Flush();
                }

                teljesUtvonal = Path.GetFullPath(fajlnev);
            }
            catch (DirectoryNotFoundException)
            {
                // Specifikus kivételkezelés: ha a célkönyvtár nem létezik.
                HibaKiirasa("Hiba: A célkönyvtár nem található a JSON mentésekor.");
            }
            catch (Exception ex)
            {
                // Általános kivételkezelés minden egyéb váratlan I/O vagy szerializálási hibára
                // (a specifikusabb catch ágak után kell állnia).
                HibaKiirasa($"Váratlan hiba a JSON írása során: {ex.Message}");
            }

            return teljesUtvonal;
        } // ExportalasJsonbe

        /// <summary>
        /// Visszaolvassa a korábban mentett JSON fájlt StreamReader és StringBuilder segítségével,
        /// majd visszaalakítja (deszerializálja) MeresiAdat objektumok listájává.
        /// </summary>
        public List<MeresiAdat> BetoltesJsonbol(string fajlnev = "uveghaz_adatok.json")
        {
            List<MeresiAdat> eredmeny = new List<MeresiAdat>();

            try
            {
                // A StringBuilder memóriahatékonyan fűzi össze a beolvasott sorokat
                // (nem hoz létre minden sorban új string példányt).
                StringBuilder sorok = new StringBuilder();

                using (StreamReader olvaso = new StreamReader(fajlnev, Encoding.UTF8))
                {
                    string sor;
                    while ((sor = olvaso.ReadLine()) != null)
                    {
                        sorok.AppendLine(sor);
                    } // while
                }

                // JSON szöveg visszaalakítása típusos C# listává.
                // A Newtonsoft.Json a szöveges enum neveket (pl. "Homerseklet") automatikusan visszaalakítja.
                List<MeresiAdat> beolvasott = JsonConvert.DeserializeObject<List<MeresiAdat>>(sorok.ToString());
                if (beolvasott != null)
                {
                    eredmeny = beolvasott;
                }
            }
            catch (FileNotFoundException)
            {
                // Akkor fut le, ha a felhasználó exportálás előtt próbál visszaolvasni.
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

        /// <summary>
        /// Hibaüzenet kiírása piros színnel, az eredeti konzolszín visszaállításával.
        /// </summary>
        private void HibaKiirasa(string uzenet)
        {
            ConsoleColor eredetiSzin = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(uzenet);
            Console.ForegroundColor = eredetiSzin;
        } // HibaKiirasa
    } // class JsonKezelo
} // namespace
