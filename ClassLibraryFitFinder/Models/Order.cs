using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ClassLibraryFitFinder
{
    public class Order
    {
        public int Order_Id { get; set; }

        public string Status { get; set; }
        public int Member_Id { get; set; }
    }
}
