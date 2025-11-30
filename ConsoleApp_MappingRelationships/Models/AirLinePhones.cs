using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class AirLinePhones
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }

        public int AirLineId { get; set; }

        public AirLine AirLine { get; set; }


    }
}
