// Készítette: Köllő Dorina
// Feladat: A mérési adatok mentése és visszatöltése helyi SQLite adatbázisból (System.Data.SQLite).
//          Automatikusan létrehozza az adatbázisfájlt és a táblát, paraméterezett SQL-t és
//          területi beállítástól független adatkonverziót használ.

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    /// <summary>
    /// Az SQLite adatbázis-kapcsolatért és az alapvető adattárolási műveletekért felelős osztály.
    /// </summary>
    public class AdatbazisKezelo
    {
        // SQLite kapcsolati sztring (Connection String): megadja a helyi adatbázisfájl nevét és verzióját.
        private readonly string kapcsolatiKarakterlanc;

        /// <summary>
        /// Beállítja a kapcsolati karakterláncot, majd gondoskodik a Meresek tábla meglétéről.
        /// Ha az adatbázisfájl még nem létezik, az SQLite az első Open() híváskor automatikusan létrehozza.
        /// </summary>
        public AdatbazisKezelo(string _adatbazisFajlnev = "uveghaz_meresek.db")
        {
            kapcsolatiKarakterlanc = $"Data Source={_adatbazisFajlnev};Version=3;";
            TablaInicializalas();
        } // konstruktor

        /// <summary>
        /// Létrehozza a Meresek táblát az SQLite fájlban, ha az még nem létezik (CREATE TABLE IF NOT EXISTS).
        /// Megjegyzések az SQLite oszloptípusokhoz:
        /// - Id: INTEGER PRIMARY KEY AUTOINCREMENT -> automatikusan növekvő egyedi azonosító.
        /// - Ertek: TEXT -> a C# decimal pontos megőrzéséhez (elkerülve a REAL lebegőpontos pontatlanságát).
        /// - Idobelyeg: TEXT -> az SQLite-ban nincs külön DATETIME típus; ISO-8601 formátumban tároljuk.
        /// - KritikusE: INTEGER -> SQLite-ban a logikai (bool) értéket 0 (hamis) vagy 1 (igaz) jelöli.
        /// </summary>
        private void TablaInicializalas()
        {
            try
            {
                // A using blokk (IDisposable) garantálja, hogy a kapcsolat és a parancs hiba esetén is lezárul.
                using (SQLiteConnection kapcsolat = new SQLiteConnection(kapcsolatiKarakterlanc))
                {
                    kapcsolat.Open();

                    string sql = @"
                        CREATE TABLE IF NOT EXISTS Meresek (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            SzenzorAzonosito TEXT NOT NULL,
                            Zona TEXT NOT NULL,
                            Tipus TEXT NOT NULL,
                            Ertek TEXT NOT NULL,
                            Mertekegyseg TEXT NOT NULL,
                            Idobelyeg TEXT NOT NULL,
                            KritikusE INTEGER NOT NULL
                        );";

                    using (SQLiteCommand parancs = new SQLiteCommand(sql, kapcsolat))
                    {
                        // ExecuteNonQuery: olyan SQL utasításokhoz, amelyek nem adnak vissza sorokat (pl. CREATE, INSERT).
                        parancs.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                HibaKiirasa($"SQLite hiba a tábla inicializálásakor: {ex.Message}");
            }
            catch (Exception ex)
            {
                HibaKiirasa($"Váratlan hiba az adatbázis inicializálásakor: {ex.Message}");
            }
        } // TablaInicializalas

        /// <summary>
        /// Egyetlen mérési rekord beszúrása a Meresek táblába paraméterezett SQL paranccsal.
        /// A paraméterek (@azonosito stb.) védenek az SQL injection támadások és a formázási hibák ellen.
        /// </summary>
        public void MeresMentese(MeresiAdat adat)
        {
            if (adat == null)
            {
                return;
            }

            try
            {
                using (SQLiteConnection kapcsolat = new SQLiteConnection(kapcsolatiKarakterlanc))
                {
                    kapcsolat.Open();

                    string sql = @"
                        INSERT INTO Meresek (SzenzorAzonosito, Zona, Tipus, Ertek, Mertekegyseg, Idobelyeg, KritikusE)
                        VALUES (@azonosito, @zona, @tipus, @ertek, @mertekegyseg, @idobelyeg, @kritikus);";

                    using (SQLiteCommand parancs = new SQLiteCommand(sql, kapcsolat))
                    {
                        parancs.Parameters.AddWithValue("@azonosito", adat.SzenzorAzonosito);
                        parancs.Parameters.AddWithValue("@zona", adat.Zona);
                        // Az enum értékét olvasható szövegként mentjük (pl. "Homerseklet").
                        parancs.Parameters.AddWithValue("@tipus", adat.Tipus.ToString());
                        // InvariantCulture: mindig pontot (.) használ tizedeselválasztónak, így független a Windows nyelvi beállításától.
                        parancs.Parameters.AddWithValue("@ertek", adat.Ertek.ToString(CultureInfo.InvariantCulture));
                        parancs.Parameters.AddWithValue("@mertekegyseg", adat.Mertekegyseg);
                        // "O" (Round-trip ISO-8601) formátum: veszteségmentesen visszaolvasható és időrendben rendezhető.
                        parancs.Parameters.AddWithValue("@idobelyeg", adat.Idobelyeg.ToString("O", CultureInfo.InvariantCulture));
                        // Logikai érték átalakítása SQLite INTEGER formátumra (true -> 1, false -> 0).
                        parancs.Parameters.AddWithValue("@kritikus", adat.KritikusE ? 1 : 0);

                        parancs.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                HibaKiirasa($"SQLite hiba a mérés mentésekor: {ex.Message}");
            }
            catch (Exception ex)
            {
                HibaKiirasa($"Váratlan hiba a mérés mentésekor: {ex.Message}");
            }
        } // MeresMentese

        /// <summary>
        /// Beolvassa az összes rögzített mérést az SQLite adatbázisból egy MeresiAdat listába
        /// a LINQ statisztikákhoz és a JSON exporthoz.
        /// </summary>
        public List<MeresiAdat> OsszesMeresLekerdezese()
        {
            List<MeresiAdat> lista = new List<MeresiAdat>();

            try
            {
                using (SQLiteConnection kapcsolat = new SQLiteConnection(kapcsolatiKarakterlanc))
                {
                    kapcsolat.Open();

                    string sql = "SELECT Id, SzenzorAzonosito, Zona, Tipus, Ertek, Mertekegyseg, Idobelyeg, KritikusE FROM Meresek;";

                    using (SQLiteCommand parancs = new SQLiteCommand(sql, kapcsolat))
                    {
                        // ExecuteReader: SELECT lekérdezés eredményének soronkénti, gyors, előrehaladó beolvasása.
                        using (SQLiteDataReader olvaso = parancs.ExecuteReader())
                        {
                            while (olvaso.Read())
                            {
                                // Az oszlopindexek (0..7) pontosan a SELECT felsorolás sorrendjét követik.
                                MeresiAdat adat = new MeresiAdat
                                {
                                    Id = olvaso.GetInt32(0),
                                    SzenzorAzonosito = olvaso.GetString(1),
                                    Zona = olvaso.GetString(2),
                                    // Szövegből visszaalakítjuk a SzenzorTipus enum értékére.
                                    Tipus = (SzenzorTipus)Enum.Parse(typeof(SzenzorTipus), olvaso.GetString(3)),
                                    // InvariantCulture-ral pontosan visszaolvassuk a tizedespontos számot decimal típusba.
                                    Ertek = decimal.Parse(olvaso.GetString(4), CultureInfo.InvariantCulture),
                                    Mertekegyseg = olvaso.GetString(5),
                                    // RoundtripKind megőrzi az eredeti DateTime.Kind információt is.
                                    Idobelyeg = DateTime.Parse(olvaso.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                                    // Az adatbázisbeli 1 -> true, 0 -> false.
                                    KritikusE = olvaso.GetInt32(7) == 1
                                };
                                lista.Add(adat);
                            } // while
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                HibaKiirasa($"SQLite hiba a mérések lekérdezésekor: {ex.Message}");
            }
            catch (Exception ex)
            {
                HibaKiirasa($"Váratlan hiba az adatok beolvasásakor: {ex.Message}");
            }

            return lista;
        } // OsszesMeresLekerdezese

        /// <summary>
        /// Adatbázis-hibaüzenet kiírása piros színnel, az eredeti konzolszín visszaállításával.
        /// </summary>
        private void HibaKiirasa(string uzenet)
        {
            ConsoleColor eredetiSzin = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(uzenet);
            Console.ForegroundColor = eredetiSzin;
        } // HibaKiirasa
    } // class AdatbazisKezelo
} // namespace
