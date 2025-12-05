using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetClinicApi.Models
{
    public class PetProfile
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        [Required]
        public string VetNotes { get; set; }

        // Prevent validation loop
        [ValidateNever]
        public Pet Pet { get; set; }
    }
}
