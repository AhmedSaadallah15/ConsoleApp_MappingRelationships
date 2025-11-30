using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class AircraftRoute
    {
        public int AircraftId { get; set; }
        public AirCraft Aircraft { get; set; }

        public int RouteId { get; set; }
        public Route Route { get; set; }

        public DateTime Arrival { get; set; }

        public int Duration { get; set; }

        public decimal Price { get; set; }

        public int NumOfPassengers { get; set; }



    }
}
