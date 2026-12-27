using System;
using System.Collections.Generic;
using System.Text;
using TrustSphere.Domain.Enums;

namespace TrustSphere.Domain.Entities
{
    public class InsuranceProduct
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public InsuranceType InsuranceType { get; set; }

        public decimal MinimumCoverage { get; set; }

        public decimal MaximumCoverage { get; set; }

        public int MinimumDuration { get; set; }

        public int MaximumDuration { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public ICollection<Policy> Policies { get; set; }
            = new List<Policy>();
    }
}
