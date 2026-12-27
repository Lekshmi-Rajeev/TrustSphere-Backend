using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Application.DTO.CustomerPolicies
{
    public class PolicyRenewalResponseDto
    {
        public int Id { get; set; }

        public int CustomerPolicyId { get; set; }

        public string PolicyNumber { get; set; } = string.Empty;

        public DateTime PreviousStartDate { get; set; }

        public DateTime PreviousEndDate { get; set; }

        public DateTime RenewedStartDate { get; set; }

        public DateTime RenewedEndDate { get; set; }

        public decimal RenewalPremium { get; set; }

        public DateTime RenewalDate { get; set; }

        public string? RenewalReference { get; set; }
    }
}
