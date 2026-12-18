using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ClassLibraryFitFinder
{
    public class Shop
    {
        public int Shop_Id { get; set; }
        public string Shop_Name { get; set; }
        public string Shop_logo { get; set; }
        public string Shop_Activity { get; set; }
        public int Gym_id { get; set; }
        [Key]
        public int Shop_Id { get; set; }

        [Required(ErrorMessage = "שם החנות הוא חובה")]
        [StringLength(100, ErrorMessage = "שם החנות יכול להכיל עד 100 תווים")]
        public string Shop_Name { get; set; }
    }
}
