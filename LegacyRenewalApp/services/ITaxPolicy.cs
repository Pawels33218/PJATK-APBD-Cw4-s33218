namespace LegacyRenewalApp
{
    internal interface ITaxPolicy
    {
        bool Supports(string country);
        decimal GetRate();
    }
}