// Készítette: Köllő Dorina
// Feladat: A mérési adatok mentése és visszatöltése helyi SQLite adatbázisból (System.Data.SQLite).

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    public class AdatbazisKezelo
    {
        private readonly string kapcsolatiKarakterlanc;

        public AdatbazisKezelo(string _adatbazisFajlnev = "uveghaz_meresek.db")
        {
            kapcsolatiKarakterlanc = $"Data Source={_adatbazisFajlnev};Version=3;";
            TablaInicializalas();
        } // konstruktor

        // Létrehozza a Meresek táblát az SQLite fájlban, ha még nem létezik.
        private void TablaInicializalas()
        {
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
                    parancs.ExecuteNonQuery();
                }
            }
        } // TablaInicializalas

        // Egyetlen mérési rekord beszúrása az adatbázisba (területi beállítástól független formátummal).
        public void MeresMentese(MeresiAdat adat)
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
                    parancs.Parameters.AddWithValue("@tipus", adat.Tipus.ToString());
                    parancs.Parameters.AddWithValue("@ertek", adat.Ertek.ToString(CultureInfo.InvariantCulture));
                    parancs.Parameters.AddWithValue("@mertekegyseg", adat.Mertekegyseg);
                    parancs.Parameters.AddWithValue("@idobelyeg", adat.Idobelyeg.ToString("O", CultureInfo.InvariantCulture));
                    parancs.Parameters.AddWithValue("@kritikus", adat.KritikusE ? 1 : 0);

                    parancs.ExecuteNonQuery();
                }
            }
        } // MeresMentese

        // Az összes rögzített mérés beolvasása LINQ elemzéshez és JSON exporthoz.
        public List<MeresiAdat> OsszesMeresLekerdezese()
        {
            List<MeresiAdat> lista = new List<MeresiAdat>();

            using (SQLiteConnection kapcsolat = new SQLiteConnection(kapcsolatiKarakterlanc))
            {
                kapcsolat.Open();

                string sql = "SELECT Id, SzenzorAzonosito, Zona, Tipus, Ertek, Mertekegyseg, Idobelyeg, KritikusE FROM Meresek;";

                using (SQLiteCommand parancs = new SQLiteCommand(sql, kapcsolat))
                {
                    using (SQLiteDataReader olvaso = parancs.ExecuteReader())
                    {
                        while (olvaso.Read())
                        {
                            MeresiAdat adat = new MeresiAdat
                            {
                                Id = olvaso.GetInt32(0),
                                SzenzorAzonosito = olvaso.GetString(1),
                                Zona = olvaso.GetString(2),
                                Tipus = (SzenzorTipus)Enum.Parse(typeof(SzenzorTipus), olvaso.GetString(3)),
                                Ertek = decimal.Parse(olvaso.GetString(4), CultureInfo.InvariantCulture),
                                Mertekegyseg = olvaso.GetString(5),
                                Idobelyeg = DateTime.Parse(olvaso.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                                KritikusE = olvaso.GetInt32(7) == 1
                            };
                            lista.Add(adat);
                        } // while
                    }
                }
            }

            return lista;
        } // OsszesMeresLekerdezese
    } // class AdatbazisKezelo
} // namespace
