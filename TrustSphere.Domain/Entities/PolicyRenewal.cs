using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Domain.Entities
{
    public class PolicyRenewal
    {
        public int Id { get; set; }

        public int CustomerPolicyId { get; set; }

        public DateTime PreviousStartDate { get; set; }

        public DateTime PreviousEndDate { get; set; }

        public DateTime RenewedStartDate { get; set; }

        public DateTime RenewedEndDate { get; set; }

        public decimal RenewalPremium { get; set; }

        public DateTime RenewalDate { get; set; }
            = DateTime.UtcNow;

        public string? RenewalReference { get; set; }

        // Navigation Property
        public CustomerPolicy? CustomerPolicy { get; set; }
    }
}
