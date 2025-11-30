using ConsoleApp_MappingRelationships.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int Address { get; set; }

        public Gender Gender { get; set; }

        public string Position { get; set; }

        public ICollection<Qualifcations> Qualifcations { get; set; } = new List<Qualifcations>();

        public int BirthDay { get; set; }
        public int BirthMonth { get; set; }
        public int BirthYear { get; set; }

        public int AirLineId { get; set; }

        public AirLine AirLine { get; set; }

    }
}
