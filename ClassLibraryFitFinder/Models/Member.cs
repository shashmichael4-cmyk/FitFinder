using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryFitFinder
{
    public class Member
    {
        [Key]
        public int Member_Id { get; set; }

        [Required(ErrorMessage = "Member name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Member_Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Member_Gmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must contain at least 6 characters")]
        public string Member_Password { get; set; }

        [Required(ErrorMessage = "Gym ID is required")]
        public int gym_Id { get; set; }
    }
}
