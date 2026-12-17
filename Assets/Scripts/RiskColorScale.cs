using UnityEngine;

namespace Orbitfolio
{
    public enum ColorMode
    {
        Risk,
        Return,
    }

    /// <summary>
    /// Maps portfolio numbers to body colors. Risk runs blue (low) through
    /// amber to red (high). Return is green/red with intensity scaled by the
    /// size of the move, so a flat holding stays muted instead of shouting.
    /// </summary>
    public static class RiskColorScale
    {
        public static Color ForHolding(Holding holding, ColorMode mode)
        {
            return mode == ColorMode.Return
                ? ForReturn(holding.DayReturn)
                : ForRisk(holding.Risk);
        }

        public static Color ForRisk(float risk)
        {
            float clamped = Mathf.Clamp01(risk);
            float hue = Mathf.Lerp(0.62f, 0f, clamped);
            return Color.HSVToRGB(hue, 0.85f, 0.95f);
        }

        public static Color ForReturn(float dayReturn)
        {
            float strength = Mathf.Clamp(Mathf.Abs(dayReturn) / 0.015f, 0.15f, 1f);
            Color baseColor = dayReturn >= 0f
                ? new Color(0.18f, 0.90f, 0.66f)
                : new Color(1.00f, 0.36f, 0.48f);
            return baseColor * (0.45f + strength * 0.55f);
        }
    }
}
