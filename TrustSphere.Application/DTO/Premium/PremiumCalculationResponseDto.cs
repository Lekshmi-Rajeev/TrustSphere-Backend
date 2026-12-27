using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Application.DTO.Premium
{
    public class PremiumCalculationResponseDto
    {
        public int PolicyId { get; set; }

        public string PolicyName { get; set; } = string.Empty;

        public decimal CoverageAmount { get; set; }

        public decimal BasePremium { get; set; }

        public decimal CoveragePremium { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalPremium { get; set; }

        public PaymentFrequency PaymentFrequency { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
