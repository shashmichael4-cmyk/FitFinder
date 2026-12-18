using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ClassLibraryFitFinder
{
    public class Gym
    {

        public int Gym_id { get; set; }

        [Required(ErrorMessage = "Write City please")]
        public int City_Id { get; set; }
        public int Gym_raiting { get; set; }
        public string Gym_address { get; set; }
        public string Gym_price { get; set; }


    }
}
