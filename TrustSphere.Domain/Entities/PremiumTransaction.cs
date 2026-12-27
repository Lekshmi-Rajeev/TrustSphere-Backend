using System;
using System.Collections.Generic;
using System.Text;
using TrustSphere.Domain.Enums;

namespace TrustSphere.Domain.Entities
{
    public class PremiumTransaction
    {
        public int Id { get; set; }

        public int CustomerPolicyId { get; set; }

        public decimal Amount { get; set; }

        public string TransactionReference { get; set; }
            = string.Empty;

        public PaymentStatus PaymentStatus { get; set; }
            = PaymentStatus.Pending;

        public PaymentFrequency PaymentFrequency { get; set; }

        public DateTime PaymentDate { get; set; }
            = DateTime.UtcNow;

        public string? PaymentMethod { get; set; }

        // Navigation Property
        public CustomerPolicy? CustomerPolicy { get; set; }
    }
}
