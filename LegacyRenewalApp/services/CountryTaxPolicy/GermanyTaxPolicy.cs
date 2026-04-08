namespace LegacyRenewalApp
{
    internal sealed class GermanyTaxPolicy : ITaxPolicy
    {
        public bool Supports(string country) => country == "Germany";
        public decimal GetRate() => 0.19m;
    }
}