using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrustSphere.Application.DTO.CustomerPolicies
{
    public class PolicyRenewalRequestDto
    {
        [Required]
        public int CustomerPolicyId { get; set; }

        [Required]
        public DateTime RenewedStartDate { get; set; }

        [Required]
        public DateTime RenewedEndDate { get; set; }
    }
}
