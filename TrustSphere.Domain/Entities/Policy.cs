using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Domain.Entities
{
    public class Policy
    {
        public int Id { get; set; }

        public int InsuranceProductId { get; set; }

        public string PolicyName { get; set; } = string.Empty;

        public string PolicyCode { get; set; } = string.Empty;

        public string TermsAndConditions { get; set; } = string.Empty;

        public decimal MinimumPremium { get; set; }

        public decimal MaximumPremium { get; set; }

        public int DurationInMonths { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key Navigation
        public InsuranceProduct? InsuranceProduct { get; set; }

        // Navigation Properties
        public ICollection<PremiumRule> PremiumRules { get; set; }
            = new List<PremiumRule>();

        public ICollection<CustomerPolicy> CustomerPolicies { get; set; }
            = new List<CustomerPolicy>();
    }
}
