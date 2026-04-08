namespace LegacyRenewalApp
{
    internal sealed class CzechRepublicTaxPolicy : ITaxPolicy
    {
        public bool Supports(string country) => country == "Czech Republic";
        public decimal GetRate() => 0.21m;
    }
}