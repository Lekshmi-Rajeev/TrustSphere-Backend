using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrustSphere.Application.DTO.InsuranceProducts
{
    public class ProductRequestDto
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public InsuranceType InsuranceType { get; set; }

        [Range(1, 100000000)]
        public decimal MinimumCoverage { get; set; }

        [Range(1, 100000000)]
        public decimal MaximumCoverage { get; set; }

        [Range(1, 600)]
        public int MinimumDuration { get; set; }

        [Range(1, 600)]
        public int MaximumDuration { get; set; }
    }
}
