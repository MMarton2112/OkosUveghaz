// Készítette: Móricz Márton
// Feladat: Az üvegházban monitorozott fizikai paraméterek típusainak felsorolása (enum).

namespace OkosUveghaz.Motor
{
    /// <summary>
    /// A szenzorhálózat által mérhető fizikai jellemzők felsorolási típusa.
    /// Az enum használata típusbiztos: elkerülhetők a szöveges elírásokból adódó hibák.
    /// </summary>
    public enum SzenzorTipus
    {
        /// <summary>Levegő hőmérséklete (°C mértékegységben).</summary>
        Homerseklet,

        /// <summary>Talaj nedvességtartalma (% mértékegységben).</summary>
        Talajnedvesseg,

        /// <summary>Megvilágítás / fényerősség (lux mértékegységben).</summary>
        Fenyerosseg
    } // enum SzenzorTipus
} // namespace
