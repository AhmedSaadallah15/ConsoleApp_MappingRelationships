using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class Transaction
    {

        public int Id { get; set; }

        public DateTime Date { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }

        public int AirLineId { get; set; }

        public AirLine AirLine { get; set; }


    }
}
