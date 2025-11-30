using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships.Models
{
    public class Crew
    {

        public int Id { get; set; }
        public string Host1 { get; set; }
        public string Host2 { get; set; }
        public string AssisPilot { get; set; }
        public string MaiPilot { get; set; }

        public int AirCraftId { get; set; }
        public AirCraft AirCraft { get; set; }

    }
}
