using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class Route
    {
        public int Id { get; set; }

        public string Classification { get; set; }

        public int Orgin { get; set; }

        public string destination { get; set; }

        public int Distance { get; set; }


        public ICollection<AircraftRoute> AircraftRoute { get; set; } = new List<AircraftRoute>();


    }
}
