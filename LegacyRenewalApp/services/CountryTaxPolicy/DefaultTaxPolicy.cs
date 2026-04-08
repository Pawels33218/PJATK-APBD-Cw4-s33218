namespace LegacyRenewalApp
{
    internal sealed class DefaultTaxPolicy : ITaxPolicy
    {
        public bool Supports(string country) => true;
        public decimal GetRate() => 0.20m;
    }
}