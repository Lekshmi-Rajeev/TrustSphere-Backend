using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrustSphere.Application.DTO.CustomerPolicies
{
    public class PolicyPurchaseRequestDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int PolicyId { get; set; }

        [Range(1, 100000000)]
        public decimal CoverageAmount { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

    }
}
