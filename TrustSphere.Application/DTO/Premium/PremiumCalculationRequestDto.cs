using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrustSphere.Application.DTO.Premium
{
    public class PremiumCalculationRequestDto
    {
        [Required]
        public int PolicyId { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        [Range(1, 100000000)]
        public decimal CoverageAmount { get; set; }

        public InsuranceType InsuranceType { get; set; }

        public string? VehicleType { get; set; }

        [Required]
        public PaymentFrequency PaymentFrequency { get; set; }
    }
}
