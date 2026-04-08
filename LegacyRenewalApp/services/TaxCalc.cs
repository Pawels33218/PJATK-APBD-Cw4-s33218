using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class TaxCalc
    {
        private readonly IEnumerable<ITaxPolicy> taxPolicies;

        public TaxCalc(IEnumerable<ITaxPolicy> taxPolicies)
        {
            this.taxPolicies = taxPolicies ?? throw new ArgumentNullException(nameof(taxPolicies));
        }

        public decimal GetTaxRate(string country)
        {
            foreach (var taxPolicy in taxPolicies)
            {
                if (taxPolicy.Supports(country))
                {
                    return taxPolicy.GetRate();
                }
            }

            throw new InvalidOperationException("No tax policy configured");
        }

        public decimal CalculateTax(string country, decimal taxBase)
        {
            return taxBase * GetTaxRate(country);
        }
    }
}