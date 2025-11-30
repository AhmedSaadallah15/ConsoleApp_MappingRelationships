using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class AirLine
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string ContactPerson { get; set; }

        public ICollection<AirLinePhones> Phones { get; set; } = new List<AirLinePhones>();


        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<AirCraft> AirCraft { get; set; } = new List<AirCraft>();

       
    }
}
