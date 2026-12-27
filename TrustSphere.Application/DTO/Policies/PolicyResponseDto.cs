using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Application.DTO.Policies
{
    public class PolicyResponseDto
    {
        public int Id { get; set; }

        public int InsuranceProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string PolicyName { get; set; } = string.Empty;

        public string PolicyCode { get; set; } = string.Empty;

        public string TermsAndConditions { get; set; } = string.Empty;

        public decimal MinimumPremium { get; set; }

        public decimal MaximumPremium { get; set; }

        public int DurationInMonths { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
