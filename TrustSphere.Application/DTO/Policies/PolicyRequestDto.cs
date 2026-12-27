using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrustSphere.Application.DTO.Policies
{
    public class PolicyRequestDto
    {
        [Required]
        public int InsuranceProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string PolicyName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string PolicyCode { get; set; } = string.Empty;

        [Required]
        public string TermsAndConditions { get; set; } = string.Empty;

        [Range(1, 10000000)]
        public decimal MinimumPremium { get; set; }

        [Range(1, 10000000)]
        public decimal MaximumPremium { get; set; }

        [Range(1, 600)]
        public int DurationInMonths { get; set; }
    }
}
