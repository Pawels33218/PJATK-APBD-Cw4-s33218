using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class RenewalPricingService
    {
        private readonly TaxCalc taxCalc;

        public RenewalPricingService()
            : this(new TaxCalc(new ITaxPolicy[]
            {
                new PolandTaxPolicy(),
                new GermanyTaxPolicy(),
                new CzechRepublicTaxPolicy(),
                new NorwayTaxPolicy(),
                new DefaultTaxPolicy()
            }))
        {
        }

        internal RenewalPricingService(TaxCalc taxCalc)
        {
            this.taxCalc = taxCalc ?? throw new ArgumentNullException(nameof(taxCalc));
        }

        public RenewalInvoice CreateInvoice(
            Customer customer,
            SubscriptionPlan plan,
            int customerId,
            string normalizedPlanCode,
            int seatCount,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            var notes = new List<string>();

            decimal discountAmount = CalculateDiscount(customer, plan, seatCount, useLoyaltyPoints, baseAmount, notes);

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Add("minimum discounted subtotal applied");
            }

            decimal supportFee = CalculateSupportFee(normalizedPlanCode, includePremiumSupport, notes);
            decimal paymentFee = CalculatePaymentFee(normalizedPaymentMethod, subtotalAfterDiscount + supportFee, notes);

            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxCalc.CalculateTax(customer.Country, taxBase);
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Add("minimum invoice amount applied");
            }

            DateTime now = DateTime.UtcNow;

            return new RenewalInvoice
            {
                InvoiceNumber = $"INV-{now:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Round(baseAmount),
                DiscountAmount = Round(discountAmount),
                SupportFee = Round(supportFee),
                PaymentFee = Round(paymentFee),
                TaxAmount = Round(taxAmount),
                FinalAmount = Round(finalAmount),
                Notes = BuildNotes(notes),
                GeneratedAt = now
            };
        }

        private decimal CalculateDiscount(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            bool useLoyaltyPoints,
            decimal baseAmount,
            List<string> notes)
        {
            decimal discountAmount = 0m;

            if (customer.Segment == "Silver")
            {
                discountAmount += baseAmount * 0.05m;
                notes.Add("silver discount");
            }
            else if (customer.Segment == "Gold")
            {
                discountAmount += baseAmount * 0.10m;
                notes.Add("gold discount");
            }
            else if (customer.Segment == "Platinum")
            {
                discountAmount += baseAmount * 0.15m;
                notes.Add("platinum discount");
            }
            else if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                discountAmount += baseAmount * 0.20m;
                notes.Add("education discount");
            }

            if (customer.YearsWithCompany >= 5)
            {
                discountAmount += baseAmount * 0.07m;
                notes.Add("long-term loyalty discount");
            }
            else if (customer.YearsWithCompany >= 2)
            {
                discountAmount += baseAmount * 0.03m;
                notes.Add("basic loyalty discount");
            }

            if (seatCount >= 50)
            {
                discountAmount += baseAmount * 0.12m;
                notes.Add("large team discount");
            }
            else if (seatCount >= 20)
            {
                discountAmount += baseAmount * 0.08m;
                notes.Add("medium team discount");
            }
            else if (seatCount >= 10)
            {
                discountAmount += baseAmount * 0.04m;
                notes.Add("small team discount");
            }

            if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
                discountAmount += pointsToUse;
                notes.Add($"loyalty points used: {pointsToUse}");
            }

            return discountAmount;
        }

        private decimal CalculateSupportFee(string normalizedPlanCode, bool includePremiumSupport, List<string> notes)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            decimal supportFee = 0m;

            if (normalizedPlanCode == "START")
            {
                supportFee = 250m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            notes.Add("premium support included");
            return supportFee;
        }

        private decimal CalculatePaymentFee(string normalizedPaymentMethod, decimal amount, List<string> notes)
        {
            if (normalizedPaymentMethod == "CARD")
            {
                notes.Add("card payment fee");
                return amount * 0.02m;
            }

            if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                notes.Add("bank transfer fee");
                return amount * 0.01m;
            }

            if (normalizedPaymentMethod == "PAYPAL")
            {
                notes.Add("paypal fee");
                return amount * 0.035m;
            }

            if (normalizedPaymentMethod == "INVOICE")
            {
                notes.Add("invoice payment");
                return 0m;
            }

            throw new ArgumentException("Unsupported payment method");
        }

        private string BuildNotes(List<string> notes)
        {
            if (notes.Count == 0)
            {
                return string.Empty;
            }

            return string.Join("; ", notes) + ";";
        }

        private decimal Round(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}