namespace LegacyRenewalApp
{
    internal sealed class PolandTaxPolicy : ITaxPolicy
    {
        public bool Supports(string country) => country == "Poland";
        public decimal GetRate() => 0.23m;
    }
}