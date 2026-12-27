using System;
using System.Collections.Generic;
using System.Text;
using TrustSphere.Domain.Enums;

namespace TrustSphere.Domain.Entities
{
    public class CustomerPolicy
    {
        public int Id { get; set; }

        // Customer Foreign Key - Member 2 Entity
        public int CustomerId { get; set; }

        // Policy Foreign Key
        public int PolicyId { get; set; }

        public string PolicyNumber { get; set; } = string.Empty;

        public decimal CoverageAmount { get; set; }

        public decimal PremiumAmount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public PolicyStatus Status { get; set; }
            = PolicyStatus.Pending;

        public DateTime PurchasedDate { get; set; }
            = DateTime.UtcNow;

        // Navigation Properties
        public Customer? Customer { get; set; }

        public Policy? Policy { get; set; }

        public ICollection<PremiumTransaction> PremiumTransactions
        { get; set; } = new List<PremiumTransaction>();

        public ICollection<PolicyRenewal> PolicyRenewals
        { get; set; } = new List<PolicyRenewal>();
    }
}
