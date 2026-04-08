namespace LegacyRenewalApp
{
    internal sealed class NorwayTaxPolicy : ITaxPolicy
    {
        public bool Supports(string country) => country == "Norway";
        public decimal GetRate() => 0.25m;
    }
}