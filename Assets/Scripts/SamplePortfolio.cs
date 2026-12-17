using System.Collections.Generic;

namespace Orbitfolio
{
    /// <summary>
    /// Synthetic sample holdings so the spatial layout can be developed and
    /// demoed before real account data exists. These are not real positions,
    /// prices, or recommendations. The next data milestone is loading a
    /// user-supplied CSV with the same columns.
    /// </summary>
    public static class SamplePortfolio
    {
        public static readonly IReadOnlyList<Holding> Holdings = new List<Holding>
        {
            new Holding("CORE", "Core Equity Fund", "US equities", 0.24f, 0.62f, 0.008f),
            new Holding("GROW", "Growth Equity Fund", "US equities", 0.14f, 0.81f, 0.014f),
            new Holding("INTL", "International Equity Fund", "International equities", 0.16f, 0.68f, -0.004f),
            new Holding("EMRG", "Emerging Markets Fund", "International equities", 0.07f, 0.88f, -0.011f),
            new Holding("BOND", "Aggregate Bond Fund", "Bonds", 0.18f, 0.28f, 0.002f),
            new Holding("TIPS", "Inflation-Protected Bonds", "Bonds", 0.06f, 0.34f, 0.001f),
            new Holding("REIT", "Real Estate Fund", "Alternatives", 0.05f, 0.74f, 0.005f),
            new Holding("GOLD", "Gold Trust", "Alternatives", 0.05f, 0.55f, -0.002f),
            new Holding("CASH", "Cash Reserve", "Cash", 0.05f, 0.05f, 0.000f),
        };

        private static readonly Dictionary<string, float> OrbitRadii =
            new Dictionary<string, float>
            {
                { "Cash", 1.7f },
                { "US equities", 2.6f },
                { "International equities", 3.7f },
                { "Bonds", 4.7f },
                { "Alternatives", 5.6f },
            };

        public static IEnumerable<KeyValuePair<string, float>> Orbits => OrbitRadii;

        public static float OrbitRadius(string assetClass)
        {
            return OrbitRadii.TryGetValue(assetClass, out float radius) ? radius : 4.2f;
        }

        public static float TotalWeight()
        {
            float total = 0f;
            foreach (Holding holding in Holdings)
            {
                total += holding.Weight;
            }
            return total;
        }
    }
}
