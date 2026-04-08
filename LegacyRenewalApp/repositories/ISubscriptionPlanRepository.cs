namespace LegacyRenewalApp
{
    internal interface ISubscriptionPlanRepository
    {
        SubscriptionPlan GetByCode(string code);
    }
}