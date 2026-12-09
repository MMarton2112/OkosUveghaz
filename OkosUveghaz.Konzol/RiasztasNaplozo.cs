// Készítette: Köllő Dorina
// Feladat: Eseménykezelő osztály, amely feliratkozik a DLL motor kritikus mérési riasztásaira,
//          számlálja azokat, és piros színnel kiemelve naplózza a konzolra.

using System;
using OkosUveghaz.Motor;

namespace OkosUveghaz.Konzol
{
    /// <summary>
    /// Eseménykezelő (feliratkozó / Subscriber) osztály a kritikus határérték-átlépések megjelenítéséhez.
    /// Különválasztja a riasztások kijelzését a szimulációs motor üzleti logikájától.
    /// </summary>
    public class RiasztasNaplozo
    {
        // Az aktuális futás során eddig beérkezett riasztások száma (kívülről csak olvasható).
        public int RiasztasokSzama { get; private set; }

        /// <summary>
        /// Eseménykezelő metódus, amely a Program.cs-ben a '+=' operátorral van feliratkoztatva
        /// a SzimulaciosMotor.KritikusErtekEsemeny eseményére.
        /// Szignatúrája — void (MeresiAdat, string) — pontosan illeszkedik a RiasztasKezeloDelegalt típushoz.
        /// </summary>
        public void RiasztasKezeles(MeresiAdat adat, string uzenet)
        {
            RiasztasokSzama++;

            // Elmentjük a konzol aktuális betűszínét, hogy a piros kiírás után pontosan visszaállíthassuk.
            ConsoleColor eredetiSzin = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;

            // A delegált mindkét paraméterét (a mérési rekord részleteit és a figyelmeztető szöveget is) megjelenítjük.
            Console.WriteLine(
                $"  [RIASZTÁS #{RiasztasokSzama}] {adat.Idobelyeg:HH:mm:ss} | " +
                $"{adat.Zona} ({adat.SzenzorAzonosito}) -> {adat.Ertek} {adat.Mertekegyseg} | {uzenet}");

            Console.ForegroundColor = eredetiSzin;
        } // RiasztasKezeles
    } // class RiasztasNaplozo
} // namespace
