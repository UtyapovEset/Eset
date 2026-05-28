using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyStore.Models
{
    public class PickupPoint
    {
        [Key]
        public int Id { get; set; }
        public string Address { get; set; }
    }
}
