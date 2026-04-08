namespace LegacyRenewalApp
{
    internal interface ICustomerRepository
    {
        Customer GetById(int customerId);
    }
}