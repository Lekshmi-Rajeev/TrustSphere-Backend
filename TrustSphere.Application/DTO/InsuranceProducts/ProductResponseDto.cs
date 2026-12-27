using System;
using System.Collections.Generic;
using System.Text;

namespace TrustSphere.Application.DTO.InsuranceProducts
{
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public InsuranceType InsuranceType { get; set; }

        public decimal MinimumCoverage { get; set; }

        public decimal MaximumCoverage { get; set; }

        public int MinimumDuration { get; set; }

        public int MaximumDuration { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
