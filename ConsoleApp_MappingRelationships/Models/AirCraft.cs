using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class AirCraft
    {
        public int Id { get; set; }

        public string Model { get; set; }

        public int Capacity { get; set; }

        public int AirLineId { get; set; }
        public AirLine AirLine { get; set; }


        public Crew Crew { get; set; }

        public ICollection<AircraftRoute> AircraftRoute { get; set; } = new List<AircraftRoute>();

    }
}
