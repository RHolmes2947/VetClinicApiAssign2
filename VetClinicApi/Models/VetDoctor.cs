using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetClinicApi.Models
{
    public class VetDoctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Specialty { get; set; }

        // FIX 1: Prevent MVC from validating this property
        [ValidateNever]
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
