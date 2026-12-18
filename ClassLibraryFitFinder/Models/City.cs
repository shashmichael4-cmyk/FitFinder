using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryFitFinder
{
    internal class City
    {
        [Key]
        public int City_Id { get; set; }

        [Required(ErrorMessage = "City name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City name must be between 2 and 50 characters")]
        public string City_Name { get; set; }


    }
}
