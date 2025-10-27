using System;
using System.ComponentModel.DataAnnotations;

namespace VendorCustomerCrud.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vendor name is required.")]
        [StringLength(100, ErrorMessage = "Vendor name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters.")]
        public string Company { get; set; } = null!;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = null!;

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string? Phone { get; set; }

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Date of registration is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfRegistration { get; set; }
    }
}
