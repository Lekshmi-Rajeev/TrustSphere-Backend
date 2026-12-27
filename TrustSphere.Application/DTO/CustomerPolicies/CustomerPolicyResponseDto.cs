using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Application.DTO.CustomerPolicies
{
    public class CustomerPolicyResponseDto
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int PolicyId { get; set; }

        public string PolicyName { get; set; } = string.Empty;

        public string PolicyNumber { get; set; } = string.Empty;

        public decimal CoverageAmount { get; set; }

        public decimal PremiumAmount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public PolicyStatus Status { get; set; }

        public DateTime PurchasedDate { get; set; }
    }
}
