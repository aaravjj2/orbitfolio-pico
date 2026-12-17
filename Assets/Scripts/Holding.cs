using System;

namespace Orbitfolio
{
    /// <summary>
    /// One portfolio position as Orbitfolio needs it for spatial layout.
    /// Values are fractions: Weight 0.24 means 24% of the portfolio,
    /// DayReturn 0.008 means +0.8% today, Risk is a 0..1 score.
    /// </summary>
    [Serializable]
    public sealed class Holding
    {
        public string Symbol;
        public string Name;
        public string AssetClass;
        public float Weight;
        public float Risk;
        public float DayReturn;

        public Holding(string symbol, string name, string assetClass,
                       float weight, float risk, float dayReturn)
        {
            Symbol = symbol;
            Name = name;
            AssetClass = assetClass;
            Weight = weight;
            Risk = risk;
            DayReturn = dayReturn;
        }

        public string Describe()
        {
            string sign = DayReturn > 0f ? "+" : string.Empty;
            return $"{Symbol} · {Name}\n" +
                   $"{AssetClass}\n" +
                   $"Weight {Weight * 100f:0.0}%   Risk {Risk * 100f:0}/100\n" +
                   $"Day return {sign}{DayReturn * 100f:0.00}%";
        }
    }
}
