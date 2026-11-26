// Készítette: Köllő Dorina
// Feladat: Eseménykezelő osztály, amely feliratkozik a kritikus mérési riasztásokra.

using System;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    public class RiasztasNaplozo
    {
        public int RiasztasokSzama { get; private set; }

        // A delegált mindkét paraméterét (a mérési objektumot és a szöveges üzenetet is) kiírja.
        public void RiasztasKezeles(MeresiAdat adat, string uzenet)
        {
            RiasztasokSzama++;

            ConsoleColor eredetiSzin = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"  [RIASZTÁS #{RiasztasokSzama}] {adat.Idobelyeg:HH:mm:ss} | " +
                $"{adat.Zona} ({adat.SzenzorAzonosito}) -> {adat.Ertek} {adat.Mertekegyseg} | {uzenet}");

            Console.ForegroundColor = eredetiSzin;
        } // RiasztasKezeles
    } // class RiasztasNaplozo
} // namespace
