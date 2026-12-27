using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Domain.Entities
{
    public class PremiumRule
    {
        public int Id { get; set; }

        public int PolicyId { get; set; }

        public int MinimumAge { get; set; }

        public int MaximumAge { get; set; }

        public decimal BasePremium { get; set; }

        public decimal CoverageRate { get; set; }

        public string? VehicleType { get; set; }

        public decimal? TaxPercentage { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public Policy? Policy { get; set; }
    }
}
