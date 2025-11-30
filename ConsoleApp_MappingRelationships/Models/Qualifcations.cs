using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class Qualifcations
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }


    }
}
