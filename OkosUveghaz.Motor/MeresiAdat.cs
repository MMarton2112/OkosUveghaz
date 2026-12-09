// Készítette: Móricz Márton
// Feladat: Egyetlen rögzített mérés adatszerkezete (DTO) adatbázisba és JSON fájlba mentéshez,
//          valamint LINQ alapú statisztikai elemzéshez.

using System;

namespace OkosUveghaz.Motor
{
    /// <summary>
    /// Adatátviteli osztály (DTO – Data Transfer Object), amely egy adott időpillanatban
    /// történt szenzormérés minden fontos adatát tárolja.
    /// A nyilvános getter/setter tulajdonságok miatt a Newtonsoft.Json könnyen tudja
    /// szerializálni és deszerializálni.
    /// </summary>
    public class MeresiAdat
    {
        // Az SQLite adatbázis által automatikusan kiosztott egyedi rekordazonosító (AUTOINCREMENT).
        public int Id { get; set; }

        // A mérést végző szenzor azonosítója (string.Empty alapérték a null-referencia hibák elkerülésére).
        public string SzenzorAzonosito { get; set; } = string.Empty;

        // Az üvegházi zóna neve, ahol a mérés készült.
        public string Zona { get; set; } = string.Empty;

        // A mért fizikai jellemző típusa (enum).
        public SzenzorTipus Tipus { get; set; }

        // A ténylegesen mért számérték (decimal a pontos tizedes tárolásért).
        public decimal Ertek { get; set; }

        // A mért érték mértékegysége ("°C", "%", "lux").
        public string Mertekegyseg { get; set; } = string.Empty;

        // A mérés pontos rögzítési időpontja.
        public DateTime Idobelyeg { get; set; }

        // Igaz (true), ha a mért érték túllépte a szenzor biztonságos (kritikus) sávját.
        // Megkönnyíti a későbbi LINQ szűréseket és a konzolos kiemelést.
        public bool KritikusE { get; set; }
    } // class MeresiAdat
} // namespace
